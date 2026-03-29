# ProductService - Deployment Guide

## Deployment Environments

### Development
- **Hosting:** Local machine (dotnet run)
- **Database:** LocalDB
- **Logging:** Console + File
- **Monitoring:** None
- **URL:** http://localhost:5000

### Staging
- **Hosting:** Azure App Service
- **Database:** Azure SQL (staging tier)
- **Logging:** Application Insights
- **Monitoring:** Azure Monitor dashboards
- **URL:** https://smartretail-staging.azurewebsites.net

### Production
- **Hosting:** Azure App Service (auto-scaled)
- **Database:** Azure SQL (premium tier, multi-region)
- **Logging:** Application Insights with retention
- **Monitoring:** Full dashboards, alerts configured
- **URL:** https://smartretail-api.azurewebsites.net

---

## Prerequisites

### Local Development
```bash
# Install .NET 10
dotnet --version  # Should show 10.x.x

# SQL Server LocalDB
sqllocaldb info mssqllocaldb
```

### Azure Deployment
```bash
# Install Azure CLI
az --version

# Login to Azure
az login

# Install Azure Functions Core Tools (if using functions)
func --version
```

---

## Local Development Deployment

### Step 1: Build the Application
```bash
cd services/ProductService
dotnet clean
dotnet build
```

**Expected Output:**
```
Build succeeded. 0 Warning(s)
```

### Step 2: Setup Database
```bash
# Create and apply migrations
dotnet ef database update \
  --project ProductService.API \
  --context ProductDbContext

# Verify schema created
sqlcmd -S "(localdb)\mssqllocaldb" -d SmartRetail_ProductService -Q "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES"
```

### Step 3: Run the API
```bash
dotnet run
```

**Expected Output:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

### Step 4: Test
```bash
# Test health
curl http://localhost:5000/health

# Test API
curl http://localhost:5000/api/v1/products
curl http://localhost:5000/swagger
```

---

## Azure Deployment (App Service)

### Note on Deployment
Since we're using Azure App Service for hosting, we deploy .NET binaries directly without Docker containerization. The Dockerfile is included in the project for reference and future use (e.g., for Container Instances or AKS), but not required for App Service deployment.ort SQL_DATABASE="ProductService"

# Create resource group
az group create \
  --name $RESOURCE_GROUP \
  --location $LOCATION

# Create SQL Server
az sql server create \
  --resource-group $RESOURCE_GROUP \
  --name $SQL_SERVER \
  --admin-user dbadmin \
  --admin-password "P@ssw0rd123!Complex"

# Create SQL Database
az sql db create \
  --resource-group $RESOURCE_GROUP \
  --server $SQL_SERVER \
  --name $SQL_DATABASE \
  --edition Standard \
  --service-objective S0

# Create App Service Plan
az appservice plan create \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE_PLAN \
  --sku B2 \
  --is-linux

# Create App Service
az webapp create \
  --resource-group $RESOURCE_GROUP \
  --plan $APP_SERVICE_PLAN \
  --name $APP_SERVICE \
  --runtime "DOTNET|10.0"

# Configure connection string
az webapp config connection-string set \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE \
  --settings ProductDb="Server=tcp:$SQL_SERVER.database.windows.net,1433;Initial Catalog=$SQL_DATABASE;Encrypt=true;TrustServerCertificate=false;Connection Timeout=30;Authentication=Active Directory Default;" \
  --connection-string-type SQLAzure
```

### Step 2: Deploy Code

#### Option A: Direct Publish
```bash
# Publish to folder
dotnet publish -c Release -o ./publish

# Deploy to App Service
cd publish
az webapp deployment source config-zip \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE \
  --src-path ../publish.zip
```

#### Option B: GitHub Actions (Recommended)

Create `.github/workflows/deploy-productservice.yml`:
```yaml
name: Deploy ProductService to Azure

on:
  push:
    branches: ["main"]
    paths:
      - "services/ProductService/**"

jobs:
  build-and-deploy:
    runs-on: ubuntu-latest

    steps:
      - uses: actions/checkout@v3

      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: "10.x"

      - name: Build
        run: dotnet build services/ProductService --configuration Release

      - name: Publish
        run: dotnet publish services/ProductService -c Release -o ./publish

      - name: Deploy to Azure
        uses: azure/webapps-deploy@v2
        with:
          app-name: smartretail-productservice
          publish-profile: ${{ secrets.AZURE_WEBAPP_PUBLISH_PROFILE }}
          package: ./publish

      - name: Run Migrations
        run: |
          dotnet ef database update \
            --project services/ProductService/ProductService.API.csproj \
            --context ProductDbContext
```

#### Option C: Azure DevOps Pipeline
```yaml
trigger:
  - main
  - paths:
    - services/ProductService/**

pool:
  vmImage: 'ubuntu-latest'

variables:
  buildConfiguration: 'Release'
  projectPath: 'services/ProductService'

steps:
- task: UseDotNet@2
  inputs:
    version: '10.x'

- task: DotNetCoreCLI@2
  displayName: Build
  inputs:
    command: 'build'
    arguments: '$(projectPath) -c $(buildConfiguration)'

- task: DotNetCoreCLI@2
  displayName: Publish
  inputs:
    command: 'publish'
    arguments: '$(projectPath) -c $(buildConfiguration) -o $(Build.ArtifactStagingDirectory)'
    publishWebProjects: false

- task: PublishBuildArtifacts@1
  inputs:
    pathToPublish: $(Build.ArtifactStagingDirectory)
    artifactName: drop
```

---

### Step 3: Apply Migrations

```bash
# Connect to Azure SQL
sqlcmd -S smartretail-sqldb.database.windows.net -U dbadmin -P "P@ssw0rd123!Complex" -d ProductService

# Run migrations via App Service Console
# Or via CI/CD pipeline before deployment

# Verify migration
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES;
```

### Step 4: Configure Application Settings

```bash
# Set Application Insights key
az webapp config appsettings set \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE \
  --settings \
    "ApplicationInsightsAgent_EXTENSION_VERSION=~3" \
    "XDT_MicrosoftApplicationInsights_Mode=recommended" \
    "ApplicationInsightsInstrumentationKey=<your-key>"

# Enable Application Insights
az webapp config appsettings set \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE \
  --settings \
    "APPINSIGHTS_ENABLED=true" \
    "ApplicationInsightsAgent_EXTENSION_VERSION=~3"
```

### Step 5: Health Check

```bash
# Test API endpoint
curl https://$APP_SERVICE.azurewebsites.net/health

# Check logs
az webapp log tail \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE

# Monitor in Azure Portal
# → Application Insights → Performance, Failures, Dependencies
```

---

## Autoscaling Configuration

```bash
# Create autoscale rule
az monitor autoscale create \
  --resource $APP_SERVICE \
  --resource-type "Microsoft.Web/sites" \
  --resource-group $RESOURCE_GROUP \
  --name "productservice-autoscale" \
  --min-count 2 \
  --max-count 10 \
  --count 2

# Scale out rule: CPU > 70%
az monitor autoscale rule create \
  --autoscale-name "productservice-autoscale" \
  --resource-group $RESOURCE_GROUP \
  --metric-name CpuPercentage \
  --metric-resource-type "Microsoft.Web/sites" \
  --metric-resource-name-field "ResourceName" \
  --operator GreaterThan \
  --threshold 70 \
  --time-grain PT1M \
  --time-window PT5M \
  --statistic Average \
  --scale-action "ChangeCount" \
  --scale-direction Increase \
  --value 1

# Scale in rule: CPU < 30%
az monitor autoscale rule create \
  --autoscale-name "productservice-autoscale" \
  --resource-group $RESOURCE_GROUP \
  --metric-name CpuPercentage \
  --metric-resource-type "Microsoft.Web/sites" \
  --operator LessThan \
  --threshold 30 \
  --time-grain PT1M \
  --time-window PT5M \
  --statistic Average \
  --scale-action "ChangeCount" \
  --scale-direction Decrease \
  --value 1
```

---

## Monitoring & Alerts

### View Application Insights Metrics
```bash
# Get key
az monitor app-insights component show \
  --resource-group $RESOURCE_GROUP \
  --app "smartretail-insights" \
  --query instrumentationKey

# Query logs (KQL)
# az monitor app-insights metrics show \
#   --resource-group $RESOURCE_GROUP \
#   --app "smartretail-insights" \
#   --metric "requests/count"
```

### Set Up Alerts

```bash
# Alert: High response time (>2s)
az monitor metrics alert create \
  --resource-group $RESOURCE_GROUP \
  --name "ProductService-HighLatency" \
  --scopes /subscriptions/{subscription-id}/resourceGroups/$RESOURCE_GROUP/providers/Microsoft.Insights/components/smartretail-insights \
  --metric-name requests/duration \
  --condition "avg > 2000" \
  --window-size PT5M \
  --evaluation-frequency PT1M \
  --action email

# Alert: High error rate (>1%)
az monitor metrics alert create \
  --resource-group $RESOURCE_GROUP \
  --name "ProductService-HighErrorRate" \
  --scopes /subscriptions/{subscription-id}/resourceGroups/$RESOURCE_GROUP/providers/Microsoft.Insights/components/smartretail-insights \
  --metric-name requests/failed \
  --condition "total > 100" \
  --window-size PT5M \
  --evaluation-frequency PT1M \
  --action email
```

---

## Rollback Procedure

### Azure App Service Slots
```bash
# Create staging slot
az webapp deployment slot create \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE \
  --slot staging

# Deploy to staging
az webapp deployment source config-zip \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE \
  --slot staging \
  --src-path ./publish.zip

# Test staging
curl https://$APP_SERVICE-staging.azurewebsites.net/health

# Swap to production
az webapp deployment slot swap \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE \
  --slot staging

# If issues, swap back
az webapp deployment slot swap \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE \
  --slot staging \
  --action swap \
  --action reset-production-slot
```

---

## Environment-Specific Configuration

### Secrets Management

```bash
# Store in Azure Key Vault
az keyvault create \
  --resource-group $RESOURCE_GROUP \
  --name smartretail-keyvault

# Add secrets
az keyvault secret set \
  --vault-name smartretail-keyvault \
  --name "ProductDb-ConnectionString" \
  --value "Server=tcp:smartretail-sqldb.database.windows.net,1433;..."

az keyvault secret set \
  --vault-name smartretail-keyvault \
  --name "ApplicationInsights-Key" \
  --value "00000000-0000-0000-0000-000000000000"

# Grant App Service access
az webapp identity assign \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE

az keyvault set-policy \
  --name smartretail-keyvault \
  --object-id <app-service-principal-id> \
  --secret-permissions get
```

### App Settings
```bash
# Production
az webapp config appsettings set \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE \
  --settings \
    "ENVIRONMENT=Production" \
    "ASPNETCORE_ENVIRONMENT=Production" \
    "LOGGING_LEVEL=Information"

# Development
az webapp config appsettings set \
  --resource-group $RESOURCE_GROUP \
  --name "smartretail-productservice-dev" \
  --settings \
    "ENVIRONMENT=Development" \
    "ASPNETCORE_ENVIRONMENT=Development" \
    "LOGGING_LEVEL=Debug"
```

---

## Troubleshooting Deployment

### Issue: Connection String Not Found
```bash
# Verify app settings
az webapp config appsettings list \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE

# Update if missing
az webapp config connection-string set \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE \
  --settings ProductDb="<connection-string>"
```

### Issue: Migrations Failed
```bash
# Check logs
az webapp log tail \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE \
  --provider "Application"

# Run migrations manually
dotnet ef database update \
  --connection "Server=smartretail-sqldb.database.windows.net;..."
```

### Issue: Application Not Starting
```bash
# Check App Service logs
az webapp log config \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE \
  --application-logging true \
  --level Error

# View detailed errors
az webapp log download \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE \
  --log-file logs.zip

unzip logs.zip
cat Shutdown_*.log
```

---

## Performance Optimization

### Database Query Performance
```bash
# Enable Query Store on Azure SQL
ALTER DATABASE ProductService SET QUERY_STORE = ON;

# Check slow queries
SELECT TOP 10 * FROM sys.query_store_query_text
ORDER BY creation_time DESC;
```

### Caching Headers
```csharp
// Add to controller actions
[HttpGet]
[ResponseCache(Duration = 3600, Location = ResponseCacheLocation.Any)]
public async Task<IActionResult> GetProductById(Guid id)
{
    // ...
}
```

### Connection Pooling
```csharp
// Already configured in ProductDbContext
// Min: 5, Max: 100
// Connection string should include: Min Pool Size=5;Max Pool Size=100;
```

---

## Security Checklist

- ✅ SQL injection protection (EF Core parameterized queries)
- ⏳ HTTPS only (enforce in production)
- ⏳ API authentication (Azure AD integration)
- ⏳ Rate limiting (API Management)
- ⏳ CORS restrictions (configure for specific domains)
- ⏳ Input validation (implemented)
- ⏳ Secrets in Key Vault (not in code)

---

## Cleanup

```bash
# Delete all resources
az group delete \
  --resource-group $RESOURCE_GROUP \
  --yes

# Or delete specific resources
az webapp delete \
  --resource-group $RESOURCE_GROUP \
  --name $APP_SERVICE

az sql database delete \
  --resource-group $RESOURCE_GROUP \
  --server $SQL_SERVER \
  --name $SQL_DATABASE

az sql server delete \
  --resource-group $RESOURCE_GROUP \
  --name $SQL_SERVER
```

---

**Last Updated:** March 29, 2026  
**Status:** Ready for Deployment ✅

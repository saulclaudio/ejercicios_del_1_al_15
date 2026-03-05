# Configuración de archivos de proyecto (.csproj) para FoodCampus
# Basado en Clean Architecture

# 1. Definir los contenidos de los archivos .csproj

$domainCsproj = @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <LangVersion>preview</LangVersion>
  </PropertyGroup>
</Project>
"@

$applicationCsproj = @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <LangVersion>preview</LangVersion>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="..\Domain\Domain.csproj" />
  </ItemGroup>
</Project>
"@

$infrastructureCsproj = @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <LangVersion>preview</LangVersion>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Dapper" Version="2.1.35" />
    <PackageReference Include="Microsoft.Data.SqlClient" Version="5.2.2" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\Application\Application.csproj" />
    <ProjectReference Include="..\Domain\Domain.csproj" />
  </ItemGroup>
</Project>
"@

$apiCsproj = @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <LangVersion>preview</LangVersion>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.Data.SqlClient" Version="5.2.2" />
    <PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.0.0" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\Application\Application.csproj" />
    <ProjectReference Include="..\Infrastructure\Infrastructure.csproj" />
  </ItemGroup>
</Project>
"@

# 2. Crear los archivos en las rutas correspondientes
Write-Host "Creando archivos .csproj..." -ForegroundColor Cyan

$domainCsproj | Out-File -FilePath "src/Domain/Domain.csproj" -Encoding utf8
$applicationCsproj | Out-File -FilePath "src/Application/Application.csproj" -Encoding utf8
$infrastructureCsproj | Out-File -FilePath "src/Infrastructure/Infrastructure.csproj" -Encoding utf8
$apiCsproj | Out-File -FilePath "src/Api/Api.csproj" -Encoding utf8

# 3. Crear el archivo de solución (.sln) y agregar los proyectos
Write-Host "Configurando la solución FoodCampus.sln..." -ForegroundColor Cyan

if (-not (Test-Path "FoodCampus.sln")) {
    dotnet new sln -n FoodCampus
}

dotnet sln FoodCampus.sln add src/Domain/Domain.csproj src/Application/Application.csproj src/Infrastructure/Infrastructure.csproj src/Api/Api.csproj

Write-Host "`n¡Listo! El proyecto ha sido configurado correctamente." -ForegroundColor Green
Write-Host "Ahora puedes ejecutar:" -ForegroundColor White
Write-Host "  dotnet restore"
Write-Host "  dotnet build"
Write-Host "  dotnet run --project src/Api"

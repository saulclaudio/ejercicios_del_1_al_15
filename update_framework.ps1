# update_framework.ps1
# Script para actualizar el TargetFramework de net8.0 a net10.0 en todos los proyectos de FoodCampus

Write-Host "Iniciando actualización de TargetFramework a .NET 10.0..." -ForegroundColor Cyan

# 1. Buscar todos los archivos .csproj dentro de la carpeta src
$csprojFiles = Get-ChildItem -Path "src" -Filter "*.csproj" -Recurse

if ($csprojFiles.Count -eq 0) {
    Write-Host "No se encontraron archivos .csproj en la carpeta src." -ForegroundColor Yellow
    exit
}

foreach ($file in $csprojFiles) {
    # 2. Leer el contenido del archivo
    $content = Get-Content -Path $file.FullName -Raw

    # 3. Reemplazar net8.0 por net10.0
    if ($content -match "net8.0") {
        $newContent = $content -replace "net8.0", "net10.0"

        # 4. Guardar los cambios automáticamente
        $newContent | Set-Content -Path $file.FullName -Encoding utf8
        
        # 5. Mostrar en la consola qué archivos fueron modificados
        Write-Host "Modificado: $($file.FullName)" -ForegroundColor Green
    }
    else {
        Write-Host "Omitido (ya actualizado o no contiene net8.0): $($file.Name)" -ForegroundColor Gray
    }
}

Write-Host "`nActualización completada exitosamente." -ForegroundColor Cyan

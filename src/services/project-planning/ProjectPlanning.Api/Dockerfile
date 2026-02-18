# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

# Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# On copie TOUT le repo (grâce à build.context: ./src dans le compose)
COPY . .

# Restaure et build le projet ciblé uniquement
# --no-restore pour la 2e étape car on vient de restaurer
RUN dotnet restore services/project-planning/ProjectPlanning.Api/ProjectPlanning.Api.csproj
RUN dotnet publish services/project-planning/ProjectPlanning.Api/ProjectPlanning.Api.csproj -c Release -o /app/publish --no-restore

# Final
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ProjectPlanning.Api.dll"]

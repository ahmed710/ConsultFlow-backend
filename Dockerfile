# ---- BASE RUNTIME ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# ---- BUILD STAGE ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy csproj and restore
COPY ProjectManagementApi.csproj ./
RUN dotnet restore

# Copy everything else
COPY . ./

# Build
RUN dotnet build "ProjectManagementApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

# ---- PUBLISH ----
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "ProjectManagementApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# ---- FINAL IMAGE ----
FROM base AS final
WORKDIR /app

# Create required folders (optional but you had them)
RUN mkdir -p /var/dpkeys \
    && mkdir -p /app/uploads

# Copy published app
COPY --from=publish /app/publish .

# Run app
ENTRYPOINT ["dotnet", "ProjectManagementApi.dll"]
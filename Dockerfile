# Stage 1: Build and publish the ASP.NET Core .NET 10 application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project file first for cached NuGet restore
COPY ["HomeTuitionConnectMiniProject.csproj", "./"]
RUN dotnet restore "HomeTuitionConnectMiniProject.csproj"

# Copy remaining project files and publish Release output
COPY . .
RUN dotnet publish "HomeTuitionConnectMiniProject.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Lightweight ASP.NET Core .NET 10 runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Ensure /app and /app/data are writable by the non-root app user for SQLite
RUN mkdir -p /app/data && chown -R $APP_UID:$APP_UID /app

COPY --from=build --chown=$APP_UID:$APP_UID /app/publish .

USER $APP_UID

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/HomeTuitionConnect.db;Foreign Keys=True;Cache=Shared;"
EXPOSE 8080

ENTRYPOINT ["dotnet", "HomeTuitionConnectMiniProject.dll"]

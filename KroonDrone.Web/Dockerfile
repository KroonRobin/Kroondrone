# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
# The database lives in /data, outside the app, so it survives updates
RUN mkdir -p /data && chown $APP_UID /data
ENV ConnectionStrings__Default="Data Source=/data/kroondrone.db"
ENV Uploads__Folder="/data/uploads"
ENV Keys__Folder="/data/keys"
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["KroonDrone.Web.csproj","."]
RUN dotnet restore "./KroonDrone.Web.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "./KroonDrone.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./KroonDrone.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
# The host handles HTTPS and tells the app about it in extra headers
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "KroonDrone.Web.dll"]
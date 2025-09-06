# Dockerfile to build and run the AutoMapperIncelemeAPI (.NET 8)
# Multi-stage build: restore/build/publish with SDK, run with ASP.NET runtime

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore (improves caching)
COPY ["AutoMapperIncelemeAPI/AutoMapperIncelemeAPI.csproj", "./AutoMapperIncelemeAPI.csproj"]
WORKDIR /src
RUN dotnet restore "./AutoMapperIncelemeAPI.csproj"

# Copy everything and publish
COPY . .
RUN dotnet publish "AutoMapperIncelemeAPI/AutoMapperIncelemeAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Listen on port 80 inside container
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80

ENTRYPOINT ["dotnet", "AutoMapperIncelemeAPI.dll"]

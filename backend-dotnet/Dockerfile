FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY backend-dotnet/PosBridge.Api.csproj ./
RUN dotnet restore
COPY backend-dotnet/ ./
RUN dotnet publish PosBridge.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
EXPOSE 8080
ENTRYPOINT ["dotnet", "PosBridge.Api.dll"]
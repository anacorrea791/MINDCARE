FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish MindCare.csproj --configuration Release --output /app/publish --force

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 80
ENTRYPOINT ["sh", "-c", "dotnet MindCare.dll --urls http://0.0.0.0:${PORT:-80}"]

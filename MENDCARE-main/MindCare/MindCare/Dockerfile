FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY MindCare.csproj .
RUN dotnet restore MindCare.csproj
COPY . .
RUN dotnet publish MindCare.csproj --configuration Release --output /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 80
ENTRYPOINT ["sh", "-c", "dotnet MindCare.dll --urls http://0.0.0.0:${PORT:-80}"]

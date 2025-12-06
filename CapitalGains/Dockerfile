FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY CapitalGains/CapitalGains.csproj CapitalGains/
RUN dotnet restore CapitalGains/CapitalGains.csproj

COPY CapitalGains/ CapitalGains/
WORKDIR /src/CapitalGains
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/runtime:9.0
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "CapitalGains.dll"]

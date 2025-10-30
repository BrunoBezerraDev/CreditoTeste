FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PropostaCreditoMS/PropostaCreditoMS.csproj", "PropostaCreditoMS/"]
COPY ["Model/Model.csproj", "Model/"]
RUN dotnet restore "PropostaCreditoMS/PropostaCreditoMS.csproj"
COPY . .
WORKDIR "/src/PropostaCreditoMS"
RUN dotnet build "PropostaCreditoMS.csproj" -c Release -o /app/build
RUN dotnet publish "PropostaCreditoMS.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PropostaCreditoMS.dll"]

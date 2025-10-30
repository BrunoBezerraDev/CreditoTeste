FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["CartaoCreditoMS/CartaoCreditoMS.csproj", "CartaoCreditoMS/"]
COPY ["Model/Model.csproj", "Model/"]
RUN dotnet restore "CartaoCreditoMS.csproj"
COPY . .
WORKDIR "/src/CartaoCreditoMS"
RUN dotnet build "CartaoCreditoMS.csproj" -c Release -o /app/build
RUN dotnet publish "CartaoCreditoMS.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CartaoCreditoMS.dll"]

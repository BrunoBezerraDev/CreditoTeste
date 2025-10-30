FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ClienteAPI/ClienteAPI.csproj", "ClienteAPI/"]
COPY ["Model/Model.csproj", "Model/"]
RUN dotnet restore "ClienteAPI/ClienteAPI.csproj"
COPY . .
WORKDIR "/src/ClienteAPI"
RUN dotnet build "ClienteAPI.csproj" -c Release -o /app/build
RUN dotnet publish "ClienteAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ClienteAPI.dll"]

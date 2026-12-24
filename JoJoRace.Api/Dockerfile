FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["JoJoRace.Api/JoJoRace.Api.csproj", "JoJoRace.Api/"]
COPY ["JoJoRace.Application/JoJoRace.Application.csproj", "JoJoRace.Application/"]
COPY ["JoJoRace.Domain/JoJoRace.Domain.csproj", "JoJoRace.Domain/"]
COPY ["JoJoRace.Infrastructure/JoJoRace.Infrastructure.csproj", "JoJoRace.Infrastructure/"]
RUN dotnet restore "JoJoRace.Api/JoJoRace.Api.csproj"
COPY . .
WORKDIR "/src/JoJoRace.Api"
RUN dotnet build "./JoJoRace.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./JoJoRace.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "JoJoRace.Api.dll"]

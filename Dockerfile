ARG REG=mcr
ARG HOST=microsoft.com

# Этап 1: Сборка и публикация
FROM ${REG}.${HOST}/dotnet/sdk:10.0 AS build
WORKDIR /src

# Копируем файлы проектов для восстановления зависимостей
COPY ["JoJoRace.Api/JoJoRace.Api.csproj", "JoJoRace.Api/"]
COPY ["JoJoRace.Application/JoJoRace.Application.csproj", "JoJoRace.Application/"]
COPY ["JoJoRace.Domain/JoJoRace.Domain.csproj", "JoJoRace.Domain/"]
COPY ["JoJoRace.Infrastructure/JoJoRace.Infrastructure.csproj", "JoJoRace.Infrastructure/"]

RUN dotnet restore "JoJoRace.Api/JoJoRace.Api.csproj"

# Копируем весь остальной исходный код и собираем релиз
COPY . .
WORKDIR "/src/JoJoRace.Api"
RUN dotnet publish "JoJoRace.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Этап 2: Финальный образ для запуска
FROM ${REG}.${HOST}/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "JoJoRace.Api.dll"]
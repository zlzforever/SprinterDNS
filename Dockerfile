FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore
RUN cd src/SprinterDNS.API && dotnet publish -c Release -o /output

FROM base AS final
WORKDIR /app
COPY --from=build /output .
ENTRYPOINT ["dotnet", "SprinterDNS.API.dll"]
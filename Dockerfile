FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY . .
RUN dotnet publish -c Release -o /common-dlls

FROM scratch
COPY --from=build /common-dlls /common-dlls
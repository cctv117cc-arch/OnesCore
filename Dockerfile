FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["OnesShotSqid/OnesShotSqid.csproj", "OnesShotSqid/"]
RUN dotnet restore "OnesShotSqid/OnesShotSqid.csproj"
COPY . .
RUN dotnet publish -c Release -o /common-dlls

FROM scratch
COPY --from=build /common-dlls /common-dlls
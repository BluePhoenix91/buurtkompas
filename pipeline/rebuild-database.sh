#!/bin/bash
# Builds up buurtkompas_dev from nothing. Run it from the repo root, on Windows too:
#
#   docker compose run --rm rebuild               everything
#   docker compose run --rm rebuild osm views     only these steps
#
# Every step can be repeated. Boundaries clear population and prices, so run those after it.
#
# Statbel files are kept in downloads/ and reused. Delete a file there to download it again.
# If Statbel refuses the download, put the file there by hand: the script says which one and where.
set -euo pipefail

# The boundaries are Statbel's sectors of 2024, so population has to be of that year too.
POPULATION_YEAR=2024
HOUSE_PRICE_YEAR=2025

ALL_STEPS=(migrate boundaries population prices osm views)
STEPS=("$@")
[ ${#STEPS[@]} -gt 0 ] || STEPS=("${ALL_STEPS[@]}")

for step in "${STEPS[@]}"; do
    [[ " ${ALL_STEPS[*]} " == *" $step "* ]] || { echo "Unknown step '$step'. Steps: ${ALL_STEPS[*]}"; exit 2; }
done

cli() {
    # TMPDIR: the importers keep their downloads in the temp folder. This makes it ./downloads on the host.
    TMPDIR=/downloads DOTNET_EnableDiagnostics=0 dotnet /artifacts/bin/Pipeline.Cli/debug/Pipeline.Cli.dll "$@"
}

# The importers ignore files with an old date, and unzipped files keep the date Statbel gave them.
reuse_downloads() {
    find /downloads -type f -exec touch {} +
}

run_step() {
    case "$1" in
        migrate)    dotnet ef database update --no-build --project src/Pipeline.Core --startup-project src/Pipeline.Api ;;
        boundaries) cli import-boundaries ;;
        population) cli import-statbel --dataset population --year $POPULATION_YEAR ;;
        prices)     cli import-statbel --dataset house-prices --year $HOUSE_PRICE_YEAR ;;
        osm)        cli import-osm ;;
        views)      cli refresh-views ;;
    esac
}

help_after_failure() {
    case "$1" in
        boundaries) echo "If the download failed, fetch this file by hand and unzip it into downloads/statbel_cache/:"
                    grep -o 'https://[^"]*geojson.zip' src/Pipeline.Cli/appsettings.json ;;
        population) echo "If the download failed, fetch this file by hand and unzip it into downloads/statbel/:"
                    grep -o 'https://[^"]*OPENDATA_SECTOREN[^"]*' src/Pipeline.Cli/appsettings.json | sed "s/{year}/$POPULATION_YEAR/" ;;
        prices)     echo "If the download failed, fetch this file by hand and put it in downloads/statbel/:"
                    grep -o 'https://[^"]*xlsx' src/Pipeline.Cli/appsettings.json ;;
        osm)        echo "The public OpenStreetMap server is often too busy. Nothing was changed: try again later." ;;
    esac
}

reuse_downloads

echo "== build"
dotnet tool restore
dotnet build src/Pipeline.Api -v quiet -clp:ErrorsOnly
dotnet build src/Pipeline.Cli -v quiet -clp:ErrorsOnly

for i in "${!STEPS[@]}"; do
    step=${STEPS[$i]}
    echo
    echo "== $step"
    if ! run_step "$step"; then
        echo
        echo "STOPPED at step '$step'."
        help_after_failure "$step"
        echo "Continue with: docker compose run --rm rebuild ${STEPS[*]:$i}"
        exit 1
    fi
done

echo
echo "DONE: ${STEPS[*]}"

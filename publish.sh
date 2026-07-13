#!/usr/bin/env bash

# ============================================================================
# Rent A Car Rajshahi - Production Release & Versioning Script
# Author: Elite Full-Stack Solution Architect & Build Engineer
# Usage: ./publish.sh [version]
# Example: ./publish.sh 1.0.0
# ============================================================================

set -e

# Colors for output
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Workspace directories
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
WEB_API_PROJECT="${SCRIPT_DIR}/src/RentACarRajshahi.WebApi/RentACarRajshahi.WebApi.csproj"
PUBLISH_ROOT="${SCRIPT_DIR}/publish"
RELEASES_ROOT="${SCRIPT_DIR}/releases"

# 1. Determine Version
DEFAULT_VERSION="1.0.0"
SUGGESTED_VERSION=""

# Check if git is available and initialized
if [ -d "${SCRIPT_DIR}/.git" ] && command -v git &> /dev/null; then
    # Get last git tag or commit hash
    LAST_TAG=$(git describe --tags --abbrev=0 2>/dev/null || echo "")
    GIT_COMMIT=$(git rev-parse --short HEAD 2>/dev/null || echo "unknown")
    
    if [ -n "$LAST_TAG" ]; then
        echo -e "${YELLOW}Last Git Tag detected: ${LAST_TAG}${NC}"
        # Simple semver increment suggestion
        if [[ $LAST_TAG =~ ^v?([0-9]+)\.([0-9]+)\.([0-9]+)$ ]]; then
            MAJOR="${BASH_REMATCH[1]}"
            MINOR="${BASH_REMATCH[2]}"
            PATCH="${BASH_REMATCH[3]}"
            SUGGESTED_VERSION="${MAJOR}.${MINOR}.$((PATCH + 1))"
        fi
    else
        SUGGESTED_VERSION=$DEFAULT_VERSION
    fi
else
    GIT_COMMIT="no-git"
    SUGGESTED_VERSION=$DEFAULT_VERSION
fi

# Determine target version
VERSION=$1
if [ -z "$VERSION" ]; then
    if [ -n "$SUGGESTED_VERSION" ]; then
        read -r -p "Enter version code [Default: $SUGGESTED_VERSION]: " VERSION
        VERSION=${VERSION:-$SUGGESTED_VERSION}
    else
        read -r -p "Enter version code [Default: $DEFAULT_VERSION]: " VERSION
        VERSION=${VERSION:-$DEFAULT_VERSION}
    fi
fi

# Clean up version string (strip leading 'v' if present)
VERSION="${VERSION#v}"

echo -e "\n${GREEN}==>${NC} Starting release process for Version: ${GREEN}v${VERSION}${NC} (Commit: ${YELLOW}${GIT_COMMIT}${NC})..."

# 2. Run dotnet clean and build validation
echo -e "${GREEN}==>${NC} Cleaning solution..."
dotnet clean "${SCRIPT_DIR}/RentACarRajshahi.sln" -c Release

# 3. Publish application with version parameters
TARGET_PUBLISH_DIR="${PUBLISH_ROOT}/v${VERSION}"
echo -e "${GREEN}==>${NC} Publishing project to ${YELLOW}${TARGET_PUBLISH_DIR}${NC}..."

dotnet publish "$WEB_API_PROJECT" \
    -c Release \
    -o "$TARGET_PUBLISH_DIR" \
    /p:Version="$VERSION" \
    /p:AssemblyVersion="$VERSION" \
    /p:FileVersion="$VERSION" \
    /p:InformationalVersion="$VERSION-$GIT_COMMIT"

# 4. Generate Version Metadata File
METADATA_FILE="${TARGET_PUBLISH_DIR}/version.json"
echo -e "${GREEN}==>${NC} Creating release metadata file..."
cat <<EOF > "$METADATA_FILE"
{
  "version": "${VERSION}",
  "commit": "${GIT_COMMIT}",
  "releaseDate": "$(date -u +"%Y-%m-%dT%H:%M:%SZ")",
  "environment": "Production",
  "kestrelPort": 90
}
EOF

# 5. Create compressed release archive
mkdir -p "$RELEASES_ROOT"
ARCHIVE_NAME="rentacar-v${VERSION}.tar.gz"
echo -e "${GREEN}==>${NC} Creating tarball package in ${YELLOW}${RELEASES_ROOT}/${ARCHIVE_NAME}${NC}..."

tar -czf "${RELEASES_ROOT}/${ARCHIVE_NAME}" -C "$TARGET_PUBLISH_DIR" .

# 6. Create symbolic link to 'latest' release
rm -f "${PUBLISH_ROOT}/latest"
ln -s "v${VERSION}" "${PUBLISH_ROOT}/latest"

# 7. Git Tagging (Optional)
if [ -d "${SCRIPT_DIR}/.git" ] && command -v git &> /dev/null; then
    read -r -p "Do you want to tag this release in Git? (y/n) [Default: n]: " TAG_CONFIRM
    if [[ "$TAG_CONFIRM" =~ ^[Yy]$ ]]; then
        git tag -a "v${VERSION}" -m "Release v${VERSION}"
        echo -e "${GREEN}==>${NC} Created Git tag ${GREEN}v${VERSION}${NC}."
        echo -e "${YELLOW}Note: Run 'git push --tags' to push tags to remote repository.${NC}"
    fi
fi

echo -e "\n${GREEN}🎉 Release build v${VERSION} completed successfully!${NC}"
echo -e "📂 Publish Folder: ${YELLOW}${TARGET_PUBLISH_DIR}${NC}"
echo -e "🔗 Latest Link  : ${YELLOW}${PUBLISH_ROOT}/latest${NC}"
echo -e "📦 Package file  : ${YELLOW}${RELEASES_ROOT}/${ARCHIVE_NAME}${NC}"
echo -e "========================================================================\n"

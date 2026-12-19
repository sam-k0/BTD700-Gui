#!/bin/bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

tar -czf "$SCRIPT_DIR/Btd700Ctl-linux-x64.tar.gz" -C "$SCRIPT_DIR/dist" btd700ctl-gui

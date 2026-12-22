#!/bin/bash
# Runs Python for Unity on macOS and Linux.
# Set DOPPEL_PYTHON to choose an interpreter; otherwise this uses the python3
# found by your login shell (so conda, pyenv and Homebrew setups are picked up).
if [ -n "$DOPPEL_PYTHON" ]; then
    exec "$DOPPEL_PYTHON" "$@"
fi
PY=$("${SHELL:-/bin/bash}" -lic 'command -v python3' 2>/dev/null | tail -n 1)
exec "${PY:-python3}" "$@"

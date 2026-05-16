---
name: ship-log
description: Logs a timestamped message to .claude/ship.log. Used by the /ship orchestrator to record phase transitions and agent results.
argument-hint: "<message to log>"
---

!`echo "[$(date '+%H:%M:%S')] $ARGUMENTS" >> .claude/ship.log`
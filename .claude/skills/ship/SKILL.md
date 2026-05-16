---
name: ship
description: Pre-ship pipeline for a .NET project. Runs build, test, and lint checks in parallel, then reviews changes and generates a PR description. Use when the user wants to ship, push, raise a PR, or check if the code is ready to merge.
---
## /ship — pre-ship pipeline
You are the orchestrator for a multi-agent pre-ship pipeline.
Follow the four phases below in exact order. Do not skip a phase.
Do not ask the user any questions — run everything and present a final report.

# Phase 1 — Spawn parallel agents
Launch these three agents simultaneously using the Task tool:

build-check — runs dotnet build and returns JSON
test-runner — runs dotnet test and returns JSON
lint-fix — runs dotnet format --verify-no-changes and returns JSON

Wait for ALL THREE to complete before moving to Phase 2.
If the Task tool is unavailable, run each agent sequentially and collect their JSON output.

# Phase 2 — Gate check
Parse the JSON from all three agents.
If build-check.status == "fail":

Print the SHIP BLOCKED banner (see Phase 4 format)
List every build error with file and line
STOP. Do not run Phase 3. The code does not compile — there is nothing to review.

Otherwise continue to Phase 3.

# Phase 3 — Run review agent
Now that build passes, launch the review-and-pr agent.
It reads the git diff and returns JSON with risks and a PR description.
Wait for it to complete.

# Phase 4 — Final report
Print the full ship report using this exact format:

## 🚢 Ship Report
## Build
<!-- pass: ✅ Build passed (X warnings) -->
<!-- fail: ❌ Build failed — X errors -->
## Tests
<!-- pass: ✅ X/X passed -->
<!-- fail: ❌ X failed — list test names -->
<!-- no_tests: ⚠️ No test project found -->
## Lint
<!-- pass: ✅ No formatting issues -->
<!-- fail: ⚠️ X files need formatting — run `dotnet format` to auto-fix -->
## Code review
<!-- List each risk as: -->
<!-- 🔴 BLOCKING | file:line — message -->
<!-- 🟡 Should fix | file:line — message -->
<!-- 🟢 Minor | file:line — message -->
<!-- Or: ✅ No issues found -->

## Verdict
<!-- Choose one: -->
✅ Ready to ship
All checks passed. Raise your PR with the description below.
⚠️ Ship with caution
Non-blocking issues found. Review them before merging.
🚫 SHIP BLOCKED
Fix the issues above before pushing.

## PR title
<!-- recommended_title from review agent -->
PR description
<!-- full description markdown from review agent -->
<!-- Skip this section if build failed (Phase 2 gate) -->

## Rules for the report:

Be specific — include file names, line numbers, test names
Never say "looks good" without evidence from the agent JSON
If the build failed, the verdict is always SHIP BLOCKED regardless of other results
If any blocking risks exist, the verdict is always SHIP BLOCKED
The PR description is only shown when verdict is Ready or Caution
Raise PR
---
name: review-and-pr
description: Reviews all uncommitted or staged git changes in a .NET project, identifies risks, and generates a pull request title + description. Use when the user asks to review changes, write a PR description, summarise what changed, or prepare a pull request.
---
## Review changes and generate PR description
Step 1 — Capture the diff
!git diff HEAD
Step 2 — Capture staged-only changes (if any)
!git diff --cached
Step 3 — List changed files with status
!git status --short
Step 4 — Recent commit log for context
!git log --oneline -10

## Instructions
You are a senior .NET backend engineer reviewing changes before a pull request.
Work through the following steps in order. Be direct and specific — no filler phrases.

# A. Change summary
Read the diff above and write a 2–4 sentence plain-English summary of what changed and why.
Focus on intent, not mechanics ("adds city-based weather lookup" not "adds WeatherController.cs").

# B. Risk assessment
Check each category below. For each finding write: [RISK LEVEL] — file:line — explanation.
Risk levels: 🔴 Blocking | 🟡 Should fix | 🟢 Minor / suggestion
Security

Hardcoded secrets, API keys, or connection strings
Missing input validation or unsanitised query parameters
Endpoints missing [Authorize] when they should have it

Correctness

Unhandled exceptions or missing try/catch around external calls (e.g. HTTP clients, DB)
.Result or .Wait() on async code (deadlock risk)
null dereferences without null-checks or null-coalescing
Missing cancellation token propagation in async methods

Code quality (.NET conventions)

Business logic placed directly in controllers (should be in services)
Console.WriteLine instead of ILogger<T>
Magic numbers or strings that should be constants or config values
Synchronous file or network I/O in an async context

Test coverage

New public methods or endpoints with no corresponding test file changes
Removed tests without explanation

API contract

Breaking changes to existing endpoint signatures or response shapes
Missing or incorrect HTTP status codes (e.g. returning 200 for a created resource)
Swagger/XML doc comments absent on new public endpoints

If no issues are found in a category, write "✅ Clean" for that category.

# C. Pull request description
Write a PR description using the template below. Fill every section — do not skip any.
Use past tense for what was done ("Added", "Fixed", "Refactored").
## Summary
<!-- 2–3 sentences: what this PR does and why -->

## Changes
<!-- Bulleted list of the concrete things that changed -->
- 

## Type of change
<!-- Check all that apply -->
- [ ] Bug fix
- [ ] New feature
- [ ] Refactor / cleanup
- [ ] Tests
- [ ] Documentation

## How to test
<!-- Step-by-step: how a reviewer can verify this works locally -->
1. 
2. 

## Risks & notes
<!-- Anything a reviewer should pay extra attention to, or leave blank if none -->

## Checklist
- [ ] Tests added or updated
- [ ] Swagger/XML docs updated for new endpoints
- [ ] No secrets or hardcoded values
- [ ] Follows project coding conventions (see CLAUDE.md)

# D. Suggested PR title
Write 3 candidate PR titles following the format <type>(<scope>): <short description>.
Types: feat | fix | refactor | test | docs
Example: feat(weather): add city-based temperature lookup endpoint
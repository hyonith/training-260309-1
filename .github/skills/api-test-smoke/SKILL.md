# API Test Smoke Skill

## Purpose
Use this skill to run a fast, repeatable smoke test for ASP.NET Core APIs in this repository.

## Scope
- Workspace-scoped for `csharp-260309-2`.
- Primary targets: `TodoApi` endpoints for Products, Todos, and Weather.
- Focus on PowerShell `Invoke-RestMethod` verification.

## Inputs
- API area to test: `products`, `todos`, `weather`, or `all`.
- Base URL (default `http://localhost:5103`).
- Optional seed payloads or query conditions.

## Workflow
1. Ensure API is running
- If port conflict appears, stop old `TodoApi` process and restart once.
- Confirm listening URL before API calls.

2. Execute smoke calls
- Products: create -> get by id -> update -> get -> delete -> list check.
- Todos: create -> get by id -> update completion -> get -> delete -> list check.
- Weather: call live endpoint with a city and validate response shape.

3. Validate response quality
- Check expected status behavior (success path and basic not-found path if requested).
- Check payload fields exist and types are reasonable.
- Ensure post-delete list/count behavior is correct.

4. Report results
- Summarize pass/fail per endpoint group.
- Include exact commands used.
- If failed, include likely cause and next fix step.

## Branching Logic
- If `address already in use`: stop existing process, rerun once.
- If `500 Internal Server Error`: capture server terminal logs and identify model/service/DI issue.
- If PowerShell URI parse error: use `${base}` style interpolation for query strings.
- If Chinese text encoding issues: set UTF-8 console output and retry.

## Completion Checks
- API process started and reachable.
- At least one successful request for each requested endpoint group.
- CRUD flow returns expected behavior end-to-end for tested groups.

## Output Format
Return in this order:
1. Test scope and base URL.
2. Commands executed.
3. Result matrix (pass/fail by endpoint group).
4. Failure diagnostics (if any) and next action.

## Example Prompts
- "Use api-test-smoke to verify all endpoints at http://localhost:5103."
- "Use api-test-smoke for todos only, include update and delete checks."
- "Use api-test-smoke and diagnose why Products create returns 500."

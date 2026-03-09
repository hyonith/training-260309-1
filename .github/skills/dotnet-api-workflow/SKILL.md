# Dotnet API Workflow Skill

## Purpose
Use this skill to deliver backend API changes in this repository with a repeatable process:
1. query the repo,
2. implement the smallest safe change,
3. verify build/tests/runtime,
4. report exact endpoints and results.

## Scope
- Workspace-scoped skill for `csharp-260309-2`.
- Optimized for ASP.NET Core Web API (`TodoApi`) and tests in `TodoApi.Tests`.

## Inputs
- Feature request or bug description.
- Optional constraints: target controller/service/model, test expectations, endpoint examples.

## Workflow
1. Query repo context
- Read related files first: controller, service, model, `Program.cs`, `AppDbContext.cs`.
- Search for existing patterns before adding new classes.
- Confirm whether there is already a service layer and tests.

2. Plan minimal change set
- Decide affected layers: model, service, controller, DI registration, tests.
- Prefer extending existing patterns over introducing new architecture.

3. Implement
- Add/update model fields with safe defaults for nullable correctness.
- Put business logic in service classes, keep controllers thin.
- Register dependencies in `Program.cs`.
- Keep endpoints RESTful and explicit in route naming.

4. Verify
- Run `dotnet build` for compile validation.
- Run `dotnet test` for regression validation.
- If API behavior changed, run a quick HTTP smoke test (PowerShell `Invoke-RestMethod`).

5. Debug branch logic
- If build fails with SDK mismatch: align `TargetFramework` and package majors.
- If runtime is 500: inspect server logs, fix model/EF mapping issues first.
- If test run blocks or hangs: stop running API process and rerun tests.
- If port bind fails: stop existing `TodoApi` process and restart.

6. Completion checks
- Build success with zero errors.
- Relevant tests pass.
- New/changed endpoints return expected status codes and payload shape.
- Response includes changed files and sample API usage.

## Quality Bar
- No controller should own heavy filtering/sorting/calculation logic.
- New business rules must be testable from service-level tests.
- Changes should avoid unrelated refactors.
- Keep API examples ready for Swagger and PowerShell usage.

## Output Format
When using this skill, return:
1. What was implemented.
2. Files changed.
3. Validation results (`build/test/smoke`).
4. Example requests for the new/changed API.

## Example Prompts
- "Use dotnet-api-workflow to add pagination to Todos API."
- "Use dotnet-api-workflow to add Product DTO mapping and update tests."
- "Use dotnet-api-workflow to debug a 500 error in Todos summary endpoint."

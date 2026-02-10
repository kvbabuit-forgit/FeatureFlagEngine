# Coding Challenge 2026 – Feature Flag Engine

## Overview
A simple, database-backed feature flag engine that supports
global defaults and user/group-level overrides with deterministic
precedence rules.

## How to Run
1. Open the solution in Visual Studio
2. Press F5
3. Swagger UI will open automatically
4. Use the API endpoints to create features, add overrides, and evaluate flags

## Core Behavior
Precedence order when evaluating a feature:
1. User override
2. Group override
3. Global default

## Design Decisions
- Core feature evaluation logic is isolated in `FeatureFlag.Core`
- API layer is thin and delegates logic to the core
- EF Core with SQLite used for persistence
- DTOs used to separate API contracts from entities

## Testing
- Unit tests focus on feature evaluation logic
- Tests cover default behavior and override precedence

## Assumptions
- A user can belong to multiple groups
- Only one override per target per feature

## Tradeoffs
- No caching implemented 
- No authentication/authorization

## Next Steps
- Region-based overrides
- In-memory caching for hot paths
- Authorization for mutation endpoints

## Known Limitations
- No pagination
- No concurrency handling

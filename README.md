# BetterSkillTree (Eco Mod)

A modular, casual-friendly skill tree and progression rebalance mod for **Eco (v0.14.x / .NET 10)**.

## Features

- **6 Starter Jobs at Level 1**: Every new player starts with `Self Improvement`, `Gathering`, `Campfire Cooking`, `Mining`, `Logging`, and `Hunting` (non-refundable).
- **Free Level-7 Mastery Unlocks**: Reaching Level 7 in a specialty sets the star cost of its follow-up specialties to **0 stars** (Skill Scroll still required). Players can still skip ahead by spending stars as usual.
  - **Carpenter**: `Carpentry 7` → `Shipwright`, `Paper Milling`; `Shipwright 7` or `Paper Milling 7` → `Composites`.
  - **Mason**: `Masonry 7` → `Pottery`, `Glassworking`; `Pottery 7` or `Glassworking 7` → `Advanced Masonry`.
  - **Cooking**: `Campfire Cooking 7` → `Cooking`, `Baking`; `Cooking 7` → `Advanced Cooking`, `Baking`; `Baking 7` → `Advanced Baking`, `Cooking`; `Advanced Cooking 7` → `Cutting Edge Cooking`.
  - **Smith**: `Mining 7` → `Smelting`, `Blacksmith`; `Smelting 7` → `Advanced Smelting`.
  - **Hunter**: `Hunting 7` → `Butchery`; `Butchery 7` → `Cooking`.
  - **Engineer**: `Basic Engineering 7` → `Mechanics`; `Mechanics 7` → `Electronics`; `Electronics 7` → `Industry`.
- **Rebalanced Recycling Skill Book**: Uses `4x Agriculture Research Paper Advanced`, `4x Geology Research Paper Advanced`, `4x Dendrology Research Paper Advanced`, and `12x Basic Research` (instead of Modern papers).
- **Player Onboarding & Commands**:
  - One-time welcome dialog on first join (`Storage/BetterSkillTree_Onboarding.txt`).
  - `/betterskilltree` (alias `/bst`) — Overview of the rework and available categories.
  - `/betterskilltree <category>` — Detailed tree for `carpenter`, `mason`, `cooking`, `smith`, `hunter`, `engineer`, `starter`, `recycling`, or `all`.
  - `/debugjobs` *(Admin only)* — Unlocks all skills at level 0 (without learning them) and grants 99 stars for testing.

## Project Structure

- [src/BetterSkillTree.Core](src/BetterSkillTree.Core) — Pure C# domain models, tree definitions, star-cost calculator, formatter, and JSON onboarding store.
- [src/BetterSkillTree.Eco](src/BetterSkillTree.Eco) — Eco server plugin (`IModInit`, `IModKitPlugin`, `IInitializablePlugin`), `Skill.CalculateStarsNeededForSpecialty` hook, events, and `/betterskilltree` command.
- [src/BetterSkillTree.Eco.UserCode](src/BetterSkillTree.Eco.UserCode) — Partial class extensions for `RecyclingSkillBookRecipe` and non-refundable starter skills.
- [tests/BetterSkillTree.Tests](tests/BetterSkillTree.Tests) — xUnit test suite covering all skill tree rules, Eco skill type mappings, formatting, and persistence.
- [scripts/deploy.ps1](scripts/deploy.ps1) — Tests and deploys `.cs` sources into `<EcoServer>\Mods\UserCode\BetterSkillTree\`.
- [scripts/cleanup.ps1](scripts/cleanup.ps1) — Removes BetterSkillTree mod files (and onboarding state) from the Eco server folder.
- [scripts/resetworld.ps1](scripts/resetworld.ps1) — Deletes the current world save (and mod onboarding state) on the Eco server for clean re-testing.
- [scripts/addadmin.ps1](scripts/addadmin.ps1) — Adds a user ID (defaults to `76561198059358888`) to `Configs/Users.eco` server admins.

## Build, Test, and Deploy

> Note: Ensure 64-bit .NET 10 SDK (`C:\Program Files\dotnet\dotnet.exe`) is used.

```powershell
# Build & run unit tests
& "C:\Program Files\dotnet\dotnet.exe" build BetterSkillTree.sln --configuration Release
& "C:\Program Files\dotnet\dotnet.exe" test BetterSkillTree.sln --configuration Release --verbosity normal

# Deploy to local Steam Eco Server
powershell -ExecutionPolicy Bypass -File scripts/deploy.ps1 -Clean

# Remove BetterSkillTree from local Steam Eco Server
powershell -ExecutionPolicy Bypass -File scripts/cleanup.ps1

# Reset the active world save on the local Steam Eco Server for fresh testing
powershell -ExecutionPolicy Bypass -File scripts/resetworld.ps1 -Force

# Add a user ID (defaults to 76561198059358888) to server admins in Configs/Users.eco
powershell -ExecutionPolicy Bypass -File scripts/addadmin.ps1
```

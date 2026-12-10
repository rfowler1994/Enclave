# Workspace and Dice Roller
## Goal
Open Dice Roller in a workspace panel, roll a die, view its history, and restore the panel arrangement and history after restarting Enclave. This slice exercises hosting, presentation separation, lifecycle, and persistence.
## Scope and Exclusions
**Included**
- First launch displays an empty workspace.
- The user can open Dice Roller in a workspace panel.
- The Dice Roller panel can be moved, resized, and closed.
- The user can select and roll one die: d4, d6, d8, d10, d12, d20, or d100.
- Each roll displays its result and adds it to a viewable history.
- Workspace arrangement and dice history are saved automatically during use.
- Normal application exit attempts to finish saving pending changes.
- Reopening the application restores the saved workspace arrangement and dice history without generating new rolls.

**Excluded**
- Creating, naming, managing, or switching between multiple layouts.
- A Library of resources.
- Modules other than Dice Roller.
- Rolling multiple dice in one operation.
- Advantage, disadvantage, modifiers, or custom dice formulas.
- Dice animations.
- Panel snapping, anchoring, and detachment.
## Acceptance Scenarios
**1. First launch**
- Given Enclave has no previously saved workspace state,
- When the application starts,
- Then it displays an empty workspace without any open module panels.
**2. Opening Dice Roller**
- Given an open workspace,
- When the user opens Dice Roller,
- Then a Dice Roller panel appears with accessible rolling controls and a history area.
**3. Supported dice and roll results**
- Given an open Dice Roller panel,
- When the user selects and rolls any supported die—d4, d6, d8, d10, d12, d20, or d100,
- Then exactly one integer result is generated between 1 and that die’s number of sides, inclusive.
- The result is displayed and added to history exactly once.
**4. Viewing history**
- Given the user has made several rolls,
- When they view the history,
- Then each entry identifies the die rolled and its result.
- Earlier entries remain accessible when the history exceeds the panel’s visible area.
**5. Moving and resizing the panel**
- Given an open Dice Roller panel,
- When the user moves or resizes it within the supported limits,
- Then its position or dimensions change accordingly.
- Dice controls, the latest result, and history remain accessible.
- Moving or resizing does not change existing results or generate another roll.
**6. Closing the panel**
- Given an open Dice Roller panel,
- When the user closes it,
- Then the panel is removed from the workspace and Enclave remains usable.
**7. Automatic saving**
- Given the workspace arrangement or dice history has changed,
- When the application remains open and its automatic save completes,
- Then the changed state has been saved without requiring a manual save action.
**8. Saving pending changes on normal exit**
- Given changes have not yet been saved automatically,
- When the user exits Enclave normally and saving succeeds,
- Then those pending changes are saved before the application closes.
**9. Restoring the workspace**
- Given a previously saved workspace containing Dice Roller and roll history,
- When Enclave is reopened,
- Then the Dice Roller panel is restored to its saved position and size.
- Its saved history is restored with the same entries and results.
- Restoration does not generate new rolls or duplicate history entries.

## Design Decisions and Open Questions 
**Established decisions**
- Follow MVVM, allowing view-specific code where appropriate.
- Enclave owns panel arrangement and coordinates module creation, closure, and restoration.
- Dice Roller owns rolling behavior and its specialized working state, including history.
- Module content appears inside an Enclave-managed workspace panel.
- Save changed state automatically and attempt to finish pending saves on normal exit.
- Restore saved results without repeating roll operations.

**1. Workspace context**
- How is that context established without implementing complete campaign and layout management? Leave room for context to be added later. For this slice we will skip it's implementation.
- How does the initial empty workspace become an arrangement that can be restored?

**2. Dice Roller instances and closure**
- Does this slice support one Dice Roller instance or multiple instances? One instance
- What happens if the user requests Dice Roller when it is already open? It flashes the already open instance
- When its panel is explicitly closed, what working state is retained?
- If Dice Roller is reopened, does it restore that history or begin a fresh session? restore history

**3. State to preserve**
- What exact information does Enclave save for the panel? location, size, type
- What exact information does Dice Roller save for its history? formula and result
- Should the selected die also be restored? not at this time. slice 1 doesn't allow for multiple dice rolls at a time so no need to select one.
- Which identifiers are needed to connect the saved panel with the correct remembered module instance?

**4. Minimal host/module contract**
- How does Enclave create Dice Roller and obtain its view? 
- How does Enclave request the state needed for saving?
- How is saved state supplied during restoration?
- How does Enclave notify the module of explicit closure?

**5. Persistence implementation**
- Where is this slice’s state stored, and in what format?
- Which information must be saved together to remain consistent?
- How are previously valid saves protected from incomplete writes?
- When does automatic saving run, and how are overlapping save requests handled?
- How is the saved format’s version identified?
- Can more than one running application instance write to the same stored state?

**6. Failure handling**
- How are saving and restoration failures reported?
- How are unsaved changes retained after a failed save?
- How is unreadable saved state preserved when opening a fallback?
- What happens if pending changes cannot be saved during normal exit?
## Implementation Steps
These steps describe the intended order at a high level. Implementation details will be decided as each step is reached, and the sequence may change as development provides feedback.
1. Create the project and launch a basic Avalonia application.
2. Display an empty workspace.
3. Open a placeholder module inside an Enclave-managed panel.
4. Support moving, resizing, and closing the panel.
5. Create Dice Roller and open it through the module-hosting mechanism.
6. Support selecting a die, rolling it, and displaying the result.
7. Add viewable dice history.
8. Automatically save the workspace arrangement and dice history, including pending changes on normal exit.
9. Restore the arrangement and history when Enclave is reopened.
10. Verify the acceptance criteria and record findings.
## Validation and Findings
*Filled in after completing implementation while validating the acceptance criteria listed above*


## Tech Debt
**Future improvement: Automatic module discovery at startup**

Enclave’s module picker and opening command now use `ModuleRegistry`, but built-in modules are still registered manually in `App.axaml.cs`.

Investigate discovering available modules at startup and having them contribute their `ModuleDefinition` registrations automatically. Adding a module should then require no changes to the central registration list, `MainViewModel`, or picker XAML.

This should eventually support third-party modules. Before implementing it, define how Enclave discovers modules, checks compatibility, creates instances, and resolves views from external assemblies—the current `ViewLocator` assumes views are in Enclave’s own assembly.

Deferred until the first vertical slice provides more experience with module creation, closure, and state restoration.
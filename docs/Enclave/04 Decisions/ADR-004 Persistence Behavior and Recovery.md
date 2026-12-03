# ADR-004: Persistence Behavior and Recovery

**Status:** Accepted

**Date:** 2026-12-02

This is Enclave's current architectural plan, not a proposal. It establishes persistence ownership, logical storage scopes, saving behavior, and recovery expectations. Physical storage and implementation mechanisms remain undecided. Future changes should explicitly revise or supersede this decision.

## Context

Enclave must restore work without requiring manual saving, preserve resource identity, and protect saved information when saving or restoration fails. Persistence must respect the ownership boundaries in [[ADR-001 State Ownership and Module Lifecycle Responsibilities]] and [[ADR-002 Separation of Concerns and Module Boundaries]].

Research and the reviewed proposal remain in [[Persistence Behavior]].

## Decision

### Persistent State and Representation

- Enclave preserves workspace context, saved layouts, the previously selected layout, and enough information to identify and restore the module instances and resources associated with those layouts. On restart, only the selected layout's instances are restored.
- Each module defines the working state needed to resume the user's work and makes it available for restoration. Restoring state does not automatically resume activity.
- Closing a module does not itself delete its saved content. Each module separately defines whether its previous working session is restored when reopened.
- Enclave records shared workspace information and the identifiers needed to restore it. Modules define the representation of specialized restoration state; Enclave does not interpret its internal meaning.
- Resource and remembered-instance identifiers remain **stable** across saving, reopening, renaming, and layout restoration.

### Logical Storage Scopes

| Scope | Information |
| --- | --- |
| **Application-wide** | Layout definitions. |
| **World** | Resources associated with a world. |
| **Campaign** | Module working state and resource selections within layouts, campaign-specific resources, and the last selected layout. |

Layout definitions are shared application-wide, while each campaign separately remembers the working state and resource selections used within them. These are logical ownership boundaries, not a choice of folders, files, or databases.

### Automatic Saving and Data Protection

- Enclave automatically saves changed information, using **debouncing** to group frequent updates. Manual saving is not required.
- On normal exit, Enclave attempts to finish saving all pending changes. After a crash, recovery uses the most recent successfully completed saves.
- Saving must protect previously valid data from incomplete updates. Information that must remain consistent together is saved and restored as a **consistent unit**. The mechanism for achieving **atomicity** is not selected here.
- If pending changes cannot be saved during a normal user-requested exit, notify the user before completing exit and allow them to remain in the application.

### Failure and Recovery

- If saving fails while Enclave is running, retain unsaved changes in memory and visibly notify the user. A failed save must not be treated as successful.
- If a module fails to restore, attempt its default view without saved state or a requested resource. If that also fails, skip the instance and restore the remaining workspace. Report the failure and preserve the original saved state for recovery.
- If workspace restoration information cannot be loaded, report the failure and offer a usable fallback without overwriting unreadable saved information.

## Rationale and Consequences

- Stable identity and explicit storage scopes support restoration while separating reusable layout definitions from campaign-specific work.
- Automatic saving reduces reliance on manual actions; shutdown attempts to save changes still pending after debouncing. Changes not successfully saved before a crash may be lost.
- Consistent save units protect against partial updates without requiring the entire application to be saved in one transaction.
- Recovery can restore usable parts of a workspace while preserving failed state for later recovery. Opening an empty fallback must not silently replace that state.
- Modules must define their persistence details individually within these shared principles; this decision does not prescribe every module's fields or reopening behavior.

## Deferred Details

- Identifier implementation, including whether to use GUIDs.
- Serialization formats, including whether to use JSON, and physical storage mechanisms and locations.
- Per-module state schemas and schema evolution.
- Debounce intervals, maximum save delays, retry mechanisms, and concrete consistency boundaries.
- Recovery implementation and the specific workspace fallback presented to the user.

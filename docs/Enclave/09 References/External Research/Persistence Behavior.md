4. **What must survive reopening, and how will saved things retain their identity?**
    
    Separate resource content, resource references, running state, and window arrangement. What happens when the same resource appears in multiple collections or campaigns?
    
    **Why it matters:** Library requires references without duplicating content. Notes need links; maps need shared marker state; Initiative Tracker needs restoration. Workspace Context also leaves open what happens to existing windows when the campaign changes.
    
    **Research:** Stable identifiers, references versus copies, serialization, files versus embedded databases, atomic saves, schema evolution, and context scoping.
    
    **Timing:** Decide the first module’s persistence behavior before implementing saving. Research identity before implementing cross-resource links. The complete Library schema, indexing, and advanced migration machinery can wait.

# My Understanding
- Stable Identifiers - 	Identifiers that continue identifying the same resource across renaming, moving, saving, and reopening. GUIDs are one possible implementation.
- Reference versus copies - 	A reference points to an existing resource; a copy creates an independent resource.
- Serialization - 	Converting in-memory information into a representation that can be stored or transmitted. It can be text or binary.
- Files - Data stored as files in the filesystem.
- Embedded databases - Databases whose engine operates inside the application rather than requiring a separate database server.
- Atomic Saves - Saving a change as an all-or-nothing operation, avoiding a partially updated result.
- Schema Evolution -	Managing changes to the expected structure and meaning of saved data over time. Migrations are transformations between versions.
- Context Scoping - Here, this means which application context information belongs to or applies within: a resource, module instance, campaign, world, or application-wide settings.

# My Proposed Answer 
*Note:* Modules will need to define these answers individually. But, I will include a module answer for each just to provide the general goal.

What must persist?
- Enclave preserves workspace context, saved layouts, the previously selected layout, and enough information to identify and restore the module instances and resources associated with those layouts. On restart, only the selected layout’s instances are restored.
- Each module defines the working state needed to resume the user’s work and makes that state available for restoration. Restoring state does not automatically resume activity.
- Closing a module does not itself delete its saved content. Each module separately defines whether its previous working session is restored when reopened.

How it is represented?
- Enclave records shared workspace information and the identifiers needed to restore it. Modules define the representation of their specialized restoration state; Enclave does not interpret its internal meaning. Resource and remembered-instance identifiers remain stable across saving, reopening, renaming, and layout restoration.

Where it is stored? 
- Layout definitions are stored application-wide. Each campaign separately remembers the module working state and resource selections used within those layouts.
	- Application-wide: Layout definitions.
	- World-scoped: Resources associated with a world.
	- Campaign-scoped: Module working state and resource selections within layouts, plus campaign-specific resources. Last selected layout.

When it is saved?
- Enclave automatically saves changed information, using **debouncing** to group frequent updates. On normal exit, it attempts to finish saving all pending changes. After a crash, recovery uses the most recent successfully completed saves.
- Saving must protect previously valid data from incomplete updates. Information that must remain consistent together should be saved and restored as a consistent unit.
- If pending changes cannot be saved, notify the user before completing exit and allow them to remain in the application.

What happens when saving or loading fails?
- If saving fails while Enclave is running, it retains unsaved changes in memory and visibly notifies the user. A failed save must not be treated as a successful save.
- If a module fails to restore, try opening its default view without saved state or a requested resource. If that also fails, skip the instance and restore the remaining workspace. Report the failure and preserve the original saved state for recovery.
- If workspace restoration information cannot be loaded, report the failure and offer a usable fallback without overwriting the unreadable saved information.

# Accepted Decision

This proposal was accepted as Enclave's current plan in [[ADR-004 Persistence Behavior and Recovery]]. That ADR is the authoritative decision record; this note preserves the research and reviewed proposal.

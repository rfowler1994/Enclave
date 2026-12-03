3. **What does “window” mean in Enclave, and what must the UI framework demonstrate?**
    
    How do freely arranged workspace windows relate to operating-system windows? Can a view be hidden without ending its underlying activity?
    
    **Why it matters:** Snapping, clamping, overlapping, temporary windows, and layout restoration shape the workspace UI. Player Screen also requires a stable external capture target. General window detachment is listed as potential functionality, so it need not become an initial requirement.
    
    **Research:** Avalonia controls versus top-level windows, UI composition, focus and input routing, layout coordinates, view lifetimes, and small feasibility prototypes.
    
    **Timing:** Explore alongside question 2, before investing heavily in the workspace shell. Full snapping behavior and cross-platform capture validation can wait until their implementation approaches.

# My Understanding

- Avalonia controls - building blocks of the UI (bttotns, text boxes, images, containers, and more) An Avalonia Window represents an operating-system window, but most controls exist inside one.
- UI Composition - Building a larger interface by combining smaller components.
- Focus and input routing - Focus identifies which element receives keyboard input. Input routing describes how events travel through the control hierarchy and which controls handle them.
- Layout Coordinates - These describe positions and dimensions relative to a particular coordinate system.
- View Lifetimes - This concerns when a view is created, attached to a UI container, shown, hidden, removed, and eventually released.
# My Proposed Answer

The proposal below was accepted as Enclave's current plan in [[ADR-003 Window Hosting and Workspace Panels]]. That ADR is the authoritative decision record; this section preserves the reviewed proposal.

1. Distinguish desktop windows from workspace panels
Enclave’s main workspace is hosted in an operating-system Window. Ordinary module views appear in workspace panels composed of Avalonia controls inside that window.

A workspace panel may look and behave like a window—supporting movement, resizing, overlapping, and closing—without being a separate operating-system window.

This gives Enclave control over workspace arrangement while the operating system manages the outer application window.

2. Separate the panel frame from module content

Enclave provides the shared panel frame: positioning, resizing, title area, close controls, and active/inactive appearance. Modules provide their content through the agreed presentation boundary.

Module content should not depend on a particular saved position or layout. Consistent with the accepted MVVM direction, view-specific interaction may use code-behind or custom controls.

3. Give Enclave responsibility for workspace interaction

Enclave manages:
- Stacking order: Which overlapping panel appears above another.
- Activation: Which panel is currently being used.
- Keyboard focus: In cooperation with the controls inside the panel.
- Movement, resizing, snapping, and anchoring.
As an initial interaction rule, clicking a panel activates it and brings it forward. Input within its content retains its intended meaning: dragging a map pans the map; dragging the panel’s title area moves the panel.

Activation and keyboard focus remain distinct—for example, activating Notes should still allow its text editor to receive typing.

4. Define arrangement relative to the workspace

Panel positions and dimensions use workspace-relative coordinates, rather than monitor coordinates. Saved layouts remember arrangement and visibility, separate from module content.

Resizing the main window must keep panels recoverable and usable. Exact rules for clamping, minimum sizes, and anchored panels remain to be defined when implementing those interactions.

5. Preserve the agreed lifecycle behavior

Showing, hiding, or removing a view does not by itself determine its module instance’s lifetime. Enclave coordinates those transitions according to the accepted lifecycle rules.

Layout switching preserves working state and required background activity. This proposal does not choose whether inactive views or instances remain in memory.

Temporary panels use the same shared presentation behavior; their unresolved lifetime and layout-switching rules remain separate.

6. Support separate desktop windows where required

Player Screen is hosted in a separate operating-system window so it can be placed on another monitor and targeted by external capture tools. Its content changes without replacing that window during normal sharing.

This supports the intended capture workflow, but reliable capture behavior across platforms still needs validation. General detachment of ordinary panels remains future functionality.

The main new choices to review are workspace panels for ordinary module views, a separate desktop window for Player Screen, and click-to-activate/bring-forward behavior. The rest largely applies your existing ownership principles to the UI.

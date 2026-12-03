# ADR-003: Window Hosting and Workspace Panels

**Status:** Accepted

**Date:** 2026-12-02

This is Enclave's current architectural plan, not a proposal. It establishes window hosting and interaction responsibilities; implementation mechanisms and the deferred behaviors below remain undecided. Future changes should explicitly revise or supersede this decision.

## Context

Enclave requires freely arranged, resizable module surfaces, saved layouts, and consistent workspace interactions. Player Screen additionally requires a separate display and capture surface. These requirements do not require every module surface to be an operating-system window.

This decision applies [[ADR-001 State Ownership and Module Lifecycle Responsibilities]] and [[ADR-002 Separation of Concerns and Module Boundaries]] to the UI. Research and the reviewed proposal remain in [[Window Definitions]].

## Decision

### Desktop Windows and Workspace Panels

- The main workspace is hosted in an operating-system **Window**. Ordinary module views appear in **workspace panels** composed of Avalonia controls inside it.
- Workspace panels support movement, resizing, overlapping, and closing without being separate operating-system windows. The operating system manages the outer desktop window; Enclave manages the panels within its workspace.
- **Player Screen** uses a separate operating-system window for second-monitor placement and external capture. Changing shared content does not replace that window during normal sharing.
- General detachment of ordinary panels remains future functionality.

### Panel Frame and Module Content

- Enclave provides the shared **panel frame** and its positioning, resizing, title area, close controls, and active/inactive appearance. Modules provide their specialized content.
- Module content does not depend on a particular saved panel position or layout.
- The accepted MVVM approach applies, with code-behind or custom controls permitted for view-specific interaction.

### Workspace Interaction

- Enclave manages **stacking order**, panel **activation**, movement, resizing, snapping, and anchoring. It coordinates **keyboard focus** with the controls inside each panel.
- Clicking a panel activates it and brings it forward. Activation and keyboard focus are distinct; controls within the panel retain their intended input behavior.
- Input routing distinguishes panel-frame operations from content operations. For example, dragging a map pans its content, while dragging the panel's title area moves the panel.

### Coordinates and Layouts

- Panel positions and dimensions use **workspace-relative coordinates**, rather than monitor coordinates. Saved layouts remember arrangement and visibility separately from module content.
- Resizing the main window must keep panels recoverable and usable. Exact clamping, minimum-size, and anchoring behavior is deferred until those interactions are implemented.

### View and Instance Lifetimes

- Showing, hiding, or removing a view does not by itself determine its module instance's lifetime. Enclave coordinates transitions according to ADR-001.
- Layout switching preserves working state and required background activity. This decision does not select an inactive-view or instance-retention policy.
- Temporary panels use the same shared presentation behavior; their lifetime and layout-switching rules remain unresolved.

## Rationale and Consequences

- Internal panels give Enclave control over arrangement and consistent workspace behavior. Enclave must implement panel interactions rather than relying on operating-system window management for each module surface.
- Separating panel frames from module content keeps shared controls and layout behavior out of module implementations.
- Player Screen's separate desktop window accommodates its display and capture requirements without making general panel detachment an initial requirement.
- A persistent Player Screen window supports capture continuity, but reliable behavior across supported operating systems and capture applications still requires validation.

## Deferred Details

- Concrete panel-hosting controls or libraries and interaction algorithms.
- Detailed focus navigation, snapping, clamping, minimum sizes, and anchoring rules.
- Temporary-panel lifetime and behavior during layout switching.
- Inactive-view and instance-retention policies, as covered by ADR-001.
- Cross-platform capture validation and future general panel detachment.

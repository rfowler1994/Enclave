5. **Which first module and end-to-end workflow will test enough of the foundation?**
    
    What should a user be able to do from opening Enclave through using the module, closing it, and reopening it?
    
    **Why it matters:** The first module determines which architectural questions need concrete answers now. Dice Roller has no planned core module interactions, so it can exercise hosting and UI separation but provides limited evidence about resource discovery. Quick Notes exercises saving, linking, multiple windows, and Library access, bringing considerably more dependencies.
    
    **Research:** Vertical slices, evolutionary architecture, acceptance scenarios, and risk-focused prototypes.
    
    **Timing:** Choose this before committing to a foundation implementation. You do not need to select the order of every subsequent module.

# My Understanding
- Vertical Slices - Small pieces of end-to-end functionality that cross the layers needed to deliver a usable behavior.
- Evolutionary Architecture -  An architecture that can adapt incrementally as requirements and understanding change.
- Acceptance Scenarios - concrete testable examples of how a feature or system should behave from an end-user's perspective
- Risk-Focused Prototypes - building a quick targeted prototype to test and resolve the highest risk assumptions in a project before committing to full-scale development. 
# My Proposed Answer
Build narrow, end-to-end workflows that deliver observable behavior and exercise a small number of architectural boundaries. Introduce shared infrastructure when a workflow needs it, then refine it when another workflow demonstrates reuse. Completing a slice does not mean completing the module.

The following order is provisional; only the first slice needs detailed planning initially.

|Order|Narrow workflow|Main architectural learning|
|---|---|---|
|**1. Workspace + Dice Roller**|Open a basic panel, roll a die, display history, and restore its arrangement and history after restarting.|Host/module boundary, presentation separation, lifecycle, and persistence.|
|**2. Image Viewer**|Open an image, pan and zoom, add one simple annotation, and restore the required state.|Resource opening, view state versus saved content, and image interaction.|
|**3. Player Screen + image sharing**|Explicitly share an image into a separate desktop window; change the shared image without replacing that window.|Separate-window hosting, a specialized integration contract, and external capture feasibility.|
|**4. Basic Notes**|Create, edit, render, save, and reopen a Markdown note through minimal resource selection.|Resource creation, identity, metadata, and opening independently of an existing module instance.|
|**5. Basic Map Viewer**|Display a map using shared image-viewing components; add a marker that opens a selected note.|Composition, reuse, and resource-opening requests between modules through Enclave.|
|**6. Soundboard + minimal layout switching**|Play one local sound, switch between two simple layouts without interrupting it, then explicitly close its panel.|Background activity, visibility versus explicit closure, and layout-dependent lifecycle behavior.|
Before implementing each slice, define its acceptance scenarios, explicit scope exclusions, and architectural uncertainty to investigate. Review the results afterward and adjust subsequent slices as needed. Shared infrastructure should support demonstrated requirements rather than anticipate every future module.

# Accepted Decision

This proposal was accepted as Enclave's current development approach in [[ADR-005 Vertical Slices and Evolutionary Development]]. That ADR is the authoritative decision record; the later slice sequence remains provisional. This note preserves the research and reviewed proposal.

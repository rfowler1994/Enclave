# ADR-005: Vertical Slices and Evolutionary Development

**Status:** Accepted

**Date:** 2026-12-02

This is Enclave's current development approach, not a proposal. The first workflow is selected; the subsequent sequence is provisional and may change as implementation provides feedback. Future changes to the approach should explicitly revise or supersede this decision.

## Context

Enclave needs a usable foundation without designing or implementing the complete application upfront. Small working features can exercise the accepted ownership, module, window, and persistence boundaries while revealing where those boundaries need refinement.

Research and the reviewed proposal remain in [[Vertical Slices]].

## Decision

- Build narrow **vertical slices**: end-to-end workflows that deliver observable behavior and exercise a small number of architectural boundaries.
- Introduce shared infrastructure when a workflow needs it, then refine it when another workflow demonstrates reuse. Infrastructure supports demonstrated requirements rather than anticipating every future module.
- Completing a slice does not mean completing the module. A module may be revisited across multiple slices.
- Begin with **Workspace + Dice Roller**: open a basic panel, roll a die, display history, and restore its arrangement and history after restarting. This exercises the host/module boundary, presentation separation, lifecycle, and persistence.
- Only the first slice needs detailed planning initially. Before implementing each slice, define its **acceptance scenarios**, explicit **scope exclusions**, and the architectural uncertainty to investigate.
- Review results after each slice and adjust subsequent slices as needed. This feedback guides **evolutionary architecture** rather than fixing the complete architecture in advance.

### Provisional Sequence

| Order | Narrow workflow | Main architectural learning |
| --- | --- | --- |
| **1. Workspace + Dice Roller** | Open a basic panel, roll a die, display history, and restore its arrangement and history after restarting. | Host/module boundary, presentation separation, lifecycle, and persistence. |
| **2. Image Viewer** | Open an image, pan and zoom, add one simple annotation, and restore the required state. | Resource opening, view state versus saved content, and image interaction. |
| **3. Player Screen + image sharing** | Explicitly share an image into a separate desktop window; change the shared image without replacing that window. | Separate-window hosting, a specialized integration contract, and external capture feasibility. |
| **4. Basic Notes** | Create, edit, render, save, and reopen a Markdown note through minimal resource selection. | Resource creation, identity, metadata, and opening independently of an existing module instance. |
| **5. Basic Map Viewer** | Display a map using shared image-viewing components; add a marker that opens a selected note. | Composition, reuse, and resource-opening requests between modules through Enclave. |
| **6. Soundboard + minimal layout switching** | Play one local sound, switch between two simple layouts without interrupting it, then explicitly close its panel. | Background activity, visibility versus explicit closure, and layout-dependent lifecycle behavior. |

## Rationale and Consequences

- The first slice combines workspace foundation work with a usable module workflow, providing feedback across the necessary layers rather than building isolated infrastructure first.
- Later workflows exercise additional boundaries and reuse without requiring complete module implementations, the full Library, or the complete layout system upfront.
- Early interfaces may need revision as real workflows expose limitations. Additional modules should reduce repeated host-specific work, but the sequence does not guarantee support for every future module without architectural changes.
- Explicit acceptance scenarios and exclusions keep slices narrow and provide evidence for deciding what to change next.

## Deferred Details

- The first slice's concrete acceptance scenarios, exclusions, and implementation plan.
- Detailed planning and final ordering of later slices.
- Complete module feature sets and infrastructure not required by the current slice.

**Status:** Accepted

**Date:** 2026-11-25

This is Enclave's current architectural plan, not a proposal. It establishes responsibility boundaries and a presentation approach; exact interfaces and implementation mechanisms remain undecided. Future changes should explicitly revise or supersede this decision.

## Context

Enclave must coordinate a modular workspace without interpreting every module's specialized content or acquiring custom rules for each integration. Modules need consistent access to shared services while retaining ownership of their behavior.

This decision complements [[ADR-001 State Ownership and Module Lifecycle Responsibilities]]. Research and the original proposal remain in [[Separation of Concerns]].

## Decision

### Host and Module Responsibilities

- **Enclave** provides shared workspace services and coordinates module instances. **Modules** own specialized content and behavior, following ADR-001's lifecycle ownership rules.
- Library operates on resource **metadata**, such as identity, name, type, opening module, and context associations. Discovery, organization, filtering, and opening must work without an active instance of the owning module. Modules interpret specialized resource content.
- A consistent **opening contract** supports opening a module with or without a requested resource. Modules may request that Enclave open another module or resource; Enclave coordinates the request, and the receiving module interprets specialized content.

### Presentation Responsibilities

Use **MVVM** to separate presentation state and user operations from controls, while allowing **code-behind** or **custom controls** for behavior directly concerned with the view.

### Composition and Optional Integrations

- Image Viewer, Map Viewer, and Dungeon Viewer reuse shared image-viewing components through **composition**, rather than inheriting the Image Viewer module class. Shared components are extracted as concrete reuse needs emerge during development.
- **Optional integrations** allow direct interaction through explicit **contracts**, without accessing another module's internal implementation. Specialized behavior remains in the participating modules.
- Enclave may provide generic **capability discovery** and instance coordination where appropriate; it should not acquire module-specific rules for each integration.
- Integration contracts are defined when concrete interactions arise. Only participating modules need to implement them. A complete third-party extension API is not being designed now.

### Campaign and World Boundaries

- A campaign is opened as its own workspace context. Whether separate workspaces use separate application windows or operating-system processes remains undecided.
- Enclave owns campaign/world context and provides it to modules. A campaign's world is selected at creation and cannot be changed in the current scope; using another world requires another campaign.
- Modules define how context affects their resources. Providing context does not prescribe a shared-base/override data model.

## Rationale and Consequences

- Metadata and opening contracts let Enclave coordinate resources without depending on their internal formats.
- Explicit integration contracts preserve specialized behavior within modules and provide a direction for future third-party participation without finalizing a public API.
- Composition supports reuse without tying specialized modules to the Image Viewer module's class hierarchy.
- MVVM provides a consistent presentation approach while preserving room for view-specific interaction and rendering code. It does not determine instance retention, view recreation, or persistence mechanisms, which remain separate implementation concerns under ADR-001.
- A campaign's fixed world association is a current product constraint, not a requirement imposed by separation of concerns.

## Deferred Details

- Exact opening, integration, and capability-discovery interfaces and mechanisms.
- Behavior when an optional integration is unavailable.
- MVVM libraries and concrete class structure.
- Workspace window/process arrangement, resource formats, reimport behavior, and world-level note sharing.

2. **Where should responsibility sit between Enclave, a module, and its UI?**
    
    What does the host need to know to open and close a module? What does a module need from the host? Which behavior should be independent of Avalonia controls?
    
    **Why it matters:** Enclave owns shared window behavior and services; modules own specialized behavior and content. Library must discover resources even when their modules are closed. Map Viewer and Dungeon Viewer reuse image capabilities, but that does not yet establish _how_ reuse should work.
    
    **Research:** Separation of concerns, cohesion and coupling, dependency direction, interfaces, composition, MVVM, and testing behavior independently of UI.
    
    **Timing:** After clarifying ownership, define only the boundaries needed by the first module. A comprehensive module SDK, dynamic loading, and a universal messaging system can wait.

# My Understanding

- Separation of Concerns - Grouping responsibilities so each part has a clear purpose and can change without forcing unrelated parts to do so.
- Cohesion and coupling - Aim for high cohesion and low coupling. Try to keep the things that are one purpose together and things that are not closely associated separate.
- Dependency Direction - Which component relies on another
- Interfaces - boundaries shared between different components. the rules, formats, or methods for communication.
- Composition - Using smaller simpler parts to build complex systems. I think this is in regards to dungeon and map viewer using image viewer as a base. Or maybe just the idea that modules in general break up the complex system. Or can even be taken further than modules will probably have different components to keep it smaller and simpler evne within the module specific code. 
- MVVM - A way of separating the ui from the actual data being displayed. so the model is the data. view is the actual ui. and data getts displayed with an abstraction layer of viewmodel before being sent to view. 
# My Proposed Answer
Enclave needs shared metadata, but not an understanding of every resource's content. For example the Enclave library needs to be able to discover, organize, filter, and open resources. With things like identity, name, and module type. This library would also need to be able to discover these things while the module has no active instance. 

Enclave should be able to create a new instance of a module. Either doing so without requesting a specific resource or by requesting a specific item from library. The module decides how to parse that request. 

Modules need to be able to request Enclave to open another module as well. For example if someone clicks a map pin in Map Viewer it should be able to open the Notes module corresponding to that pin.

Some modules will need to be able to communicate between each other. Such as Encounter Builder and Initiative Tracker being able to pass agreed information. 

Map Viewer and Dungeon Viewer reuse capabilities from Image Viewer. Because all features in image viewer are features that should also be usable in Map Viewer and Dungeon viewer I imagine them being extensions of the image viewer class. Where they inherit that base functionality and then expand it with their additional features. 

Resources might need a way to establish shared resource identity versus campaign specific state. Like if a dungeon is created in dungeon viewer and then used in two campaigns. The exploration done in Campaign A should not affect exploration in Campaign B. Although now I am wondering if this is really how this should work. Like I'm picturing the final workflow of how this would work and I think it adds a complexity to the end user I might want to avoid. Like for example I plan on creating eventually a standalone application for creating a dungeon. This tool would be able to do the advance things I was imaging like defeining walls, lights, etc. And then we would establish a language for that tool to communicate it to the dungeon viewer so the information can be parsed. Maybe instead of trying to keep a shared base state on totp of campaign specific edits the user would just have to import that dungeon to the two campaigns separately. Or if we talk about dungeon viewr before that tool is created i imagine someone just uploading a file from dungeon scrawl and similarly they would update it to both campaigns. I think that might be a cleaner solution for the end user without adding a weird complexity of forcing the user to define each edit as campaign specific or system wide but it's something we can discuss. 

There is obviously the interface for module -> Enclav and Enclvae -> module. But should there be allowed to be module -> module? Like they would be exceptions when they exist but like things like party viewer interacting with dungeon viewer is one that might make sense for dragging portraits to tokens on dungeon. Or should those interactions essentially go through some kind of generic interface in enclave so it's module -> Enclave -> module? And if we allow module -> module would that still be acceptable for like 3rd party or private plugins when we add support for that?


# Refined Proposal

The principles below were accepted as Enclave's current plan in [[ADR-002 Separation of Concerns and Module Boundaries]]. That ADR is the authoritative decision record; this section preserves the research summary.

## Host and Module Responsibilities

- **Enclave** provides shared workspace services and coordinates module instances. **Modules** own specialized content and behavior, following the existing lifecycle ownership rules.
- Library operates on shared resource **metadata**, such as identity, name, type, opening module, and context associations. Discovery, organization, filtering, and opening must work without an active instance of the owning module. Modules interpret their resources' specialized content.
- A consistent **opening contract** supports opening a module with or without a requested resource. Modules may request that Enclave open another module or resource; Enclave coordinates the request, and the receiving module interprets the specialized content.

## Presentation Responsibilities

Use **MVVM** to separate presentation state and user operations from controls, while allowing **code-behind** or **custom controls** for behavior directly concerned with the view.

## Composition and Optional Integrations

- Image Viewer, Map Viewer, and Dungeon Viewer reuse shared image-viewing components through **composition**, rather than inheriting the Image Viewer module class.
- **Optional integrations** allow direct interaction through explicit **contracts**, without accessing another module's internal implementation. Specialized behavior remains in the participating modules.
- Enclave may provide generic **capability discovery** and instance coordination where appropriate. It should not acquire module-specific rules to support each integration.
- Integration contracts are defined when concrete interactions arise. Only participating modules need to implement them; a complete third-party extension API is not being designed now.

## Campaign and World Boundaries

- A campaign is opened as its own workspace context. Whether separate workspaces use separate application windows or operating-system processes remains undecided.
- Enclave owns campaign/world context and provides it to modules. A campaign's world is selected at creation and cannot be changed in the current scope; using another world requires another campaign.
- Enclave provides world and campaign context; modules define how that context affects their resources. Providing context does not prescribe a shared-base/override data model.

## Deferred Details

Exact interfaces, discovery mechanisms, and behavior when an optional integration is unavailable remain to be defined during implementation. Resource formats, reimport behavior, and world-level note sharing are not settled here.

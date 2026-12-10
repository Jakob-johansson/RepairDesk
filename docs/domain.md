# Domain rules

## Work order status flow

```mermaid
stateDiagram-v2
    [*] --> Received
    Received --> Diagnosing
    Diagnosing --> WaitingForParts
    Diagnosing --> InRepair
    WaitingForParts --> InRepair
    InRepair --> WaitingForParts
    InRepair --> Done
    Done --> PickedUp
    Cancelled --> PickedUp
    PickedUp --> [*]
```

**Cancelling:** a work order can be cancelled from any status before `Done` (Received, Diagnosing, WaitingForParts, InRepair). The customer then picks up the unrepaired device.

Any transition not described above is rejected.

## Inventory

Each spare part tracks **stock** and **reserved** quantity. **Available** = stock - reserved.

| Action | Stock | Reserved | Rule |
|---|---|---|---|
| Restock | + | | Quantity must be positive |
| Reserve | | + | Cannot exceed available |
| Release | | − | Cannot exceed reserved |
| Consume | − | − | Only reserved parts can be consumed |
| Write off | − | | Only available parts; reason is recorded |

A part is **low on stock** when available < minimum stock.

## Work orders and parts

| Event | Effect on inventory |
|---|---|
| Part added to work order | Part is reserved |
| Part removed from work order | Part is released |
| Work order → Done | All parts are consumed (lines kept as history) |
| Work order → Cancelled | All parts are released (lines removed) |

Parts cannot be changed on a work order that is Done, PickedUp or Cancelled.

## Design decisions

- **Write-offs only from available stock.** A reserved part that turns out to be dead on arrival is first released, then written off, then a new one is reserved. Three explicit steps instead of special cases.
- **Parts are consumed when the repair is Done**, not when they are added, so a cancelled repair never removes parts from stock.
- **All rules lives in the domain model.** Entities validate themselves in their constructors and methods, so an invalid state cannot be created from the API or anywhere else.
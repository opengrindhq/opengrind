## Pattern

A stream of timestamped events where you only ever ask about a recent window.

## Key insight

Timestamps arrive in order, so an event that has left the window never comes back. The events still in the window are always the most recent ones, which sit at the end of the list, and the expired ones are always at the front.

## Questions that lead there

1. How long does a hit need to be kept?
2. If you count every stored hit on each query, how much work is that after many calls?
3. Which stored hits can a query ever have to skip, and where are they?
4. Once a hit is too old, will a later query ever count it again?
5. Which end of your storage should you trim, and how often?

## Traps

- **Counting the hit exactly 300 seconds old.** The window is open at its start. Let them run `boundary-expiry`.
- **Splitting time into fixed blocks.** A window can straddle a block edge. Let them run `across-bucket-edge`.
- **Many hits at one second.** Each hit must be counted. Let them run `same-second-burst`.

## Prerequisites

- Queues and how they add at one end and remove from the other.
- Amortized cost: a removal that happens once per item costs little overall.

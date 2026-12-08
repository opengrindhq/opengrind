## Pattern

Simulate a resource that is spent at a steady rate and refilled at fixed marks. Then see whether the whole process can be counted without stepping through it.

## Key insight

A refill needs the tank to reach its mark, and the reserve has to have fuel. Count the refills that can happen, and the total burned follows directly.

## Questions that lead there

1. How far does each litre take the truck, and when does a refill come?
2. What happens at the mark if the main tank is empty at that moment?
3. What happens to the reserve when it runs out?
4. How many marks can the main tank reach before it runs dry?
5. What limits the number of refills: the reserve, or the marks?
6. Can you count the refills without stepping through each litre?

## Traps

- **Refilling after the reserve is empty.** Ask: "What is the reserve when it reaches zero?" Let them run `reserve-runs-out`.
- **Skipping a refill at an empty tank.** Ask whether a refill is due at the mark when the fifth litre empties the tank. Let them run `empty-at-mark`.

## Prerequisites

- Integer division and remainders.
- Stepping through a process one unit at a time, then counting it in one step.

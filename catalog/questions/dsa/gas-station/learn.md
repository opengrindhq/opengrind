## Pattern

A single pass that keeps a running balance and jumps the start forward when the balance fails.

## Key insight

If the tank runs dry somewhere in a stretch, no start inside that stretch can finish the lap. So the candidate can jump past the whole stretch. Then the total fuel is checked once, because a reset alone does not prove the circle can be driven.

## Questions that lead there

1. With two stops, when does a start fail? Try both starts by hand.
2. If the car runs dry at stop 5 starting from stop 1, what about starting from stop 3?
3. What is the car's fuel at the end of a lap if the total fuel is less than the total cost?
4. Why must the check on the total come after the walk, not before it?
5. How many times does the walk look at each stop?

## Traps

- **The first stop that looks good.** Ask: "Does covering its own leg mean the car gets round?" Let them run `first-positive-trap`.
- **No total check.** Ask: "If the circle has less fuel than it needs, what should come back?" Let them run `total-not-checked-trap`.
- **Ties.** Ask which index to return when several stops work. Let them run `ties-smallest`.

## Prerequisites

- Running totals over an array.
- Reasoning about why a greedy jump is safe.

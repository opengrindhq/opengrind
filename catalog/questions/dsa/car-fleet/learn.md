## Pattern

Sort by one coordinate, then walk the items in order and keep the best value seen so far, counting a new group only when an item beats it.

## Key insight

A car behind cannot arrive before the car in front, so the latest arrival seen so far is the arrival of the fleet a car would join. A car starts a new fleet exactly when its own arrival is strictly later.

## Questions that lead there

1. Which car's arrival is never slowed down by anything?
2. Can a car behind arrive earlier than the car in front of it?
3. If a car catches a fleet, what arrival does it end up with?
4. In what order should the cars be walked, and why?
5. What single value is enough to decide whether a car starts a new fleet?
6. How can you compare two arrival times exactly, using only whole numbers?

## Traps

- **Comparing speeds.** Ask: "Does a faster car always reach the destination later than the car it catches?" Let them run `speed-trap`.
- **Comparing with the raw time of the car ahead.** Ask what arrival the car ahead really has. Let them run `nearest-raw-trap`.
- **Multiplying in 32 bits.** Ask how big the cross-multiplied products can get. Let them run `value-limits-pair`.
- **Counting a tie as a new fleet.** Ask what happens to a car that reaches the destination at the same moment as a fleet. Let them run `all-merge-at-target`.

## Prerequisites

- Sorting items with a key.
- Comparing two fractions with cross-multiplication, and knowing that the products can reach 10^12.

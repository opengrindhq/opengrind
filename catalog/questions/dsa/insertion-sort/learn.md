## Pattern

Build a sorted front one element at a time, and move each new element into its place.

## Key insight

The front of the array is always sorted. A new element only has to move left past the bigger values in front of it, and then it stops. Moving those bigger values right by one opens the gap it drops into.

## Questions that lead there

1. Suppose the first three elements are already sorted. What has to happen to a fourth element that is smaller than all of them?
2. How many places does that element move? What decides when it stops?
3. What happens to the values it passes on the way?
4. Does the front stay sorted after the move? Why?
5. How much work is one element, and how many elements are there?

## Traps

- **Stopping at the second slot.** The first element never gets a chance to move left. Let them run `two-desc`.
- **One swap per element.** A single swap with the left neighbour is not enough when a value has to travel further. Let them run `three-reversed`.
- **Overwriting the key.** Writing the new element into the array before the bigger values have moved loses a value. Let them run `smallest-last`.

## Prerequisites

- Arrays and indices.
- Loops that move backwards.
- Reasoning about what a loop has already guaranteed.

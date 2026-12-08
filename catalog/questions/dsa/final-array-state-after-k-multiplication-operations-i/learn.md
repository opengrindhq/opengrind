## Pattern

Maintain a dynamically ordered collection of pairs using a min-heap or repeatedly simulate greedy choices.

## Key insight

Each step depends on the current minimum element of the array. Multiplying an element by a factor can increase it above other numbers, so the minimum element changes dynamically between operations. Using `(value, index)` pairs guarantees correct tie-breaking while enabling fast logarithmic updates.

## Questions that lead there

1. Does the minimum element stay at the same index throughout all operations?
2. When multiple elements have the exact same minimum value, how must the tie be resolved?
3. How many elements are modified in each step?
4. What data structure maintains elements in sorted order under repeated extractions and insertions?

## Traps

- **Assuming the minimum index does not change.** Multiplying the minimum can make it larger than other elements, shifting the minimum elsewhere; test with `rank-shift-trap`.
- **Breaking ties by highest index.** The rules require updating the first occurrence of the minimum value; test with `tie-index-trap`.

## Prerequisites

- Priority queue / min-heap operations.
- Simulation and basic array manipulation.

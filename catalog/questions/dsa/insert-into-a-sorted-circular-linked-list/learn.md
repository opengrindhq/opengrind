## Pattern

Walk once around a ring and find the one spot where the order breaks.

## Key insight

A sorted circle has exactly one drop, from its largest value back to its smallest. A new value that does not fit between two neighbours belongs at that drop.

## Questions that lead there

1. If the list were a plain line instead of a ring, where would the new value go?
2. Which pair of neighbours could the new value sit between?
3. Where does the order go down, and what happens at that spot?
4. What about a value bigger than everything, or smaller than everything?
5. Could more than one place be right? Does the answer have to be one place?

## Traps

- **Forgetting the drop.** Ask what should happen to a value below every other one. Let them run `below-min-wrap`.
- **Strict comparisons.** Ask what happens when the new value equals a neighbour. Let them run `duplicate-join`.
- **Empty and single circles.** Ask what an empty circle should return. Let them run `empty-negative` and `single-equal`.

## Prerequisites

- Arrays, and one pass over them.
- Sorted order, and what a repeated value does to a comparison.

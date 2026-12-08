## Pattern

Sort once, then answer each query with a search for the cut point.

## Key insight

After sorting, the values at most `x` always form a run at the start. So the count is a single position, and a search finds it without checking each value.

## Questions that lead there

1. Scan `b` for one element of `a`. How many steps is that? How many steps for all of `a`?
2. If `b` were in order, which values would be at most `x`? Where would they sit?
3. Could you find that boundary without checking every value?
4. Once `b` is sorted, does the boundary move as you change `x`? What does that tell you about the search?

## Traps

- **Strict comparison.** Ask whether a value equal to the element should count. Let them run `equal-only-trap`.
- **Scanning B from the front.** Ask what the scan can assume about the order of B. Let them run `unsorted-b-trap`.

## Prerequisites

- Sorting a list and reading its order.
- Binary search for a boundary in a sorted list.

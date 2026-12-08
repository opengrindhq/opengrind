## Pattern

Use the list's own positions as a place to remember which small values are present, so no extra storage is needed.

## Key insight

With n values, the answer is at most n + 1. So only values from 1 to n matter, and each one has a natural place: the index one less than itself.

## Questions that lead there

1. If the answer is k, which values must be in the list, and how many values does that take?
2. Which values in the list can you ignore, and why?
3. If every value from 1 to n sat in its place, which place would be the first wrong one?
4. A value you swap into a place might be out of place too. What should you do with it?
5. When can you stop moving a value and move on to the next index?

## Traps

- **Swapping each index only once.** Ask: "The value you just moved, is it in its place now?" Let them run `one-pass-trap`.
- **Stopping at n - 1.** Ask: "If the list holds 1, 2 and 3, what could the answer be?" Let them run `full-run-trap`.
- **Repeats and out-of-range values.** Ask what happens to a second copy of a value that is already in place. Let them run `all-equal` and `overflow-edges`.

## Prerequisites

- Arrays, indices and swaps.
- Why a loop that moves values can still finish in linear time.
- Sorting and set lookup as simpler ways to solve the same problem.

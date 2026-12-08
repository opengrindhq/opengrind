## Pattern

In sorted data, all copies of a value sit in one block. Find the block's edges and the size is the difference.

## Key insight

Count the values below `target` in the array, and the values at most `target`. The gap between those two positions is exactly the number of copies. Each position is the first spot past a boundary, so both come from the same kind of search.

## Questions that lead there

1. Where would `target` go if you inserted it into the array?
2. Where do the copies of `target` start?
3. Where do they end? Is the next value after them ever `target`?
4. If you knew the first position past the copies and the first position of them, what would you subtract?
5. How can you find each of those two positions without reading every element?
6. What happens when `target` is absent? Do the two positions still make sense?

## Traps

- **Stopping at the first match.** Ask how many copies there are when the array has many. Let them run `many-copies`.
- **Assuming the copies run to the end.** Ask what comes after the last copy. Let them run `mid-run`.

## Prerequisites

- Arrays and index arithmetic.
- Searching a sorted array by halving the range.

## Pattern

Counting matches between two groups of values, where the copies of a value pair with the copies of its opposite.

## Key insight

Only the number of copies matters. Each copy of a positive value pairs with each copy of its negative, so one positive value contributes its count times the count of its negative. Looking at the positive side only means each pair is counted once.

## Questions that lead there

1. Write the brute force out loud. How many pairs of positions is that for 100,000 values?
2. Does the order of two positions matter for whether they form a pair?
3. If a value appears three times, how many matches does each copy of its negative get?
4. Can you count all the copies of each value in one pass?
5. Once you know the copies of `v` and the copies of `-v`, how many pairs are there between them?
6. Which side of each pair can you look at so that it is counted once?

## Traps

- **Counting distinct values.** Ask what happens when a value repeats. Let them run `duplicate-trap`.
- **Counting both sides.** Ask whether the pair at positions 0 and 1 is different from the pair at positions 1 and 0. Let them run `double-count-trap`.

## Prerequisites

- Arrays and a single pass over them.
- Counting with a dictionary from value to count.

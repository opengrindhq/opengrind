## Pattern

Sort in your head, then read off the answer from how many values come before the target. The positions are a block, so you only need where the block starts and how long it is.

## Key insight

Sorting puts every smaller value in front of every copy of the target. So the copies start at the number of smaller values, and there are as many positions as copies. Nothing else about the order matters.

## Questions that lead there

1. If you sort the list, which values end up in front of the first 4 in the example?
2. Are the copies of the target next to each other after sorting? Where does that group start?
3. How could you find where the group starts without sorting anything?
4. How many positions does the group take up?
5. Put those two numbers together. What does the answer look like?

## Traps

- **Returning the original positions.** `shifted-sevens` fails when the sorted positions differ from the given ones.
- **Returning only the first copy.** `all-target` has four copies, and the answer needs all four positions.
- **Starting the count at 1.** `smallest-value` shows the first position is 0, not 1.

## Prerequisites

- Arrays and reading them by index.
- Sorting, and what it does to the order of equal values.
- Counting items that meet a condition in one pass.

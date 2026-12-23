## Pattern

Two pointers that both move forward: one ends the left part, the other starts the right part, and the block between them is cut out.

## Key insight

As the left part grows, its last value never gets smaller. A right value that was too small to follow it stays too small, so the start of the right part never moves back.

## Questions that lead there

1. Show `question`. After one block is cut out, what pieces are left?
2. What must be true inside each piece, and where the two meet?
3. How would you find the shortest block with no cleverness at all? Show `every-block`, then step through it.
4. How many blocks is that for 100,000 values, and what does checking one cost?
5. Look at the finished grid. In each row that has a cut that works, where does the first one sit, compared with the row above?
6. Start with an empty left part. How early can the right part start? Show the start of `join`.
7. The left part now ends on 2. Can the right part still start at 1?
8. When the left part grows to end on 4, could the 1 be of use again? Step through `join`.
9. When does the left part have to stop growing?
10. How many steps can the two pointers take in all?

## Traps

- **Keeping only the right part.** Ask whether some left values can stay too. Let them run `prefix-trap`.
- **Joining the two parts without comparing the values where they meet.** Ask what the last kept left value must be compared with. Let them run `fit-trap`.
- **Calling equal neighbours out of order.** Ask whether a list of equal values needs any cut at all. Let them run `all-equal-row`.
- **Counting one value too many.** Both pointers sit on values that stay. Ask how many values lie strictly between them. Let them run `example-4`.

## Prerequisites

- Scanning a list from either end.
- Checking that a list never goes down by comparing neighbours.

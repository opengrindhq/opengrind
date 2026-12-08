## Pattern

A fixed-size window that slides along a list, keeping a running total that is updated at its two ends.

## Key insight

Moving a block of fixed size changes its total by only two numbers: one enters and one leaves. Updating the total this way costs constant work per step, so the whole list is covered in one pass.

## Questions that lead there

1. How many numbers do two neighbouring blocks have in common?
2. When a block moves one place, which numbers change?
3. How would you update the total instead of adding it up again?
4. Which block should the loop finish with, and does it reach it?
5. Should the average be divided before or after you compare totals? Does it matter?

## Traps

- **The last block.** Ask whether the final block can be the best one. Let them run `best-at-end-trap`.
- **Old numbers kept.** Ask what should leave the block as it moves on. Let them run `grows-trap`.

## Prerequisites

- Indexing a list, and loops over a range of indices.
- Adding and subtracting a running total.

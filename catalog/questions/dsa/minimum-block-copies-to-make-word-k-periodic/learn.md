## Pattern

Work out what one target costs, then count to find the cheapest target in one pass.

## Key insight

Every block is either kept or overwritten, and each overwrite is one operation. So the text that the most blocks hold leaves the fewest blocks to overwrite. The answer is the number of blocks minus the largest count.

## Questions that lead there

1. Show `question`. Which blocks already match here, and which one would you overwrite?
2. Can copying ever make a text that no block had at the start?
3. Suppose we choose one block's text as the target. Which blocks need an operation, and how many each?
4. How would you find the best target with no cleverness at all? Show `every-target`, then step through it.
5. Each row of the grid has the same number of cells. What happens to the orange part when the green part grows?
6. Some rows came out the same. What did those comparisons teach us?
7. So what is the one thing you need to know about each text? How could you get it for all of them in one pass? Show `one-pass`, then step through it.
8. After two blocks, one text was in the lead. Why was it too early to choose it?
9. Two texts share the largest count. Does it matter which one is the target?

## Traps

- **Using the first block as the target.** Ask: what if no other block matches the first one? Let them run `first-block-rare`, where that gives 3 and the answer is 1.
- **Counting different texts instead of blocks.** Ask whether one operation can fix two blocks. Let them run `one-stray-block`, where different texts minus one gives 2 and the answer is 3.
- **Returning the largest count itself.** Ask what the answer should be when nothing needs changing. Let them run `repeat-pattern`, where that gives 3 and the answer is 0.
- **Moving one letter at a time.** Ask where the second block starts. Let them run `all-same-letter`, where the count of overlapping pieces gives -6 and the answer is 0.

## Prerequisites

- Cutting a string into pieces of equal length.
- A hash map from a text to its count.

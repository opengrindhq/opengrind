## Pattern

Two pointers, one through each list of blocks, where each step takes as many entries as both current blocks still have.

## Key insight

The product can only change where a block of either list ends. Until then both values stay the same, so one multiplication covers the whole stretch.

## Questions that lead there

1. Show `question`. What does the block `[2, 3]` stand for? Which entries does it multiply with?
2. How would you get the products with no cleverness at all? Show `every-entry`, then step through it.
3. Which of those multiplications did you do more than once in a row?
4. How many entries can 100,000 blocks stand for? What does that do to this approach?
5. Show `stretches`. What has to happen for the product to change from one column to the next?
6. You stand at the start of a stretch and know how many entries each current block has left. How long is the stretch?
7. After you take that many, what is left on each side? Which side moves on?
8. Show `walk`, then step through it. Before each step, say how many entries it will take.
9. In the third step, why does the answer not get a new block?
10. How many steps can there be, at most, for `n` and `m` blocks?

## Traps

- **Adding every stretch as its own block.** Ask: "Can two different multiplications give the same product?" Let them run `merge-across-runs`.
- **Moving both indexes every step.** Ask what one long block does when the other list has three short ones. Let them run `split-runs`.
- **Adding a count of one each step.** Ask how many entries that one multiplication stood for. Let them run `zero-value`.
- **Comparing the input values to decide on a merge.** Ask what zero times anything gives. Let them run `negative-times-zero`.

## Prerequisites

- Moving an index through a list with a while loop.
- Reading and changing the last item of a list.

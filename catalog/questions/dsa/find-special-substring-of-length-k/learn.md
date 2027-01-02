## Pattern

One pass over the runs of a string: remember where the current block started, and measure the block when it ends.

## Key insight

A whole block already holds every equal letter beside it, so its neighbours need no check. Only its length has to be compared with k, once, when the block is over.

## Questions that lead there

1. Show `question`. Which blocks do you see, and how long is each?
2. You find k equal letters side by side. What else must you check before you say true?
3. Show `every-window`, then step through it. Why does each window before the last one fail?
4. The first two windows read the same block. What one fact about that block would have settled both?
5. You read the letters one at a time. At which moment do you know how long a block is?
6. The block started at `start`, and the first different letter is at `i`. How long is the block?
7. Show `measure-blocks`, then step through it until the first block ends. Where does the next block start?
8. Show `last-block-lost`, then step through it. What would have ended the last block?
9. How can the same check end it? Go back to `measure-blocks` and look at its last step.
10. How many steps does the loop take for `n` letters? Does `k` change that?

## Traps

- **Saying true too early.** Returning as soon as k equal letters are read fails on `neighbour-trap`. Ask how long the whole block is.
- **Losing the last block.** Measuring only when a different letter comes fails on `end-block`. Ask which line measures the final block.
- **Accepting a longer block.** Testing for at least k fails on `block-too-long`. Ask what "exactly" rules out.
- **Starting the next block one letter late.** The letter that ends a block is the first of the next one. Moving start past it fails on `block-of-three`.

## Prerequisites

- Reading a string by position.
- Working out a length from two positions.

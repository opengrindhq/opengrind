## Pattern

One depth-first walk that judges every block by how far back each part below it can get. Then a shortcut that works only because the grid has two rows.

## Key insight

Closing a block cuts off each part of the walk below it that can't get back above it. Number the blocks in the order they are reached, and keep for each a low, the smallest number its part can get back to. A child whose low is not below the block's number is cut off. The groups left are the cut-off parts, plus one for the side the block was reached from. With two rows this comes down to one shape: three open neighbours and two closed corners.

## Questions that lead there

1. Show `question`. Which block would you close to leave three groups, and why not one of the others?
2. How would you test one block with no cleverness at all? Show `close-each`, then step through it. Before each step, ask how many groups will be left.
3. How much work is that when each row has 100,000 blocks?
4. Now walk the open blocks once, going deeper first. You step from a block to a new one. What must the part below have, to stay joined when you close the block you came from?
5. Each block gets a number when it is first reached. What one number could a block keep to say how far back its part can get?
6. Show `one-walk`, then step through it. Each time a block is finished, ask which two cells to compare and what they say.
7. The top middle block has two parts cut off below it. Why does closing it leave three groups and not two?
8. Show `way-round`, then step through it. Ask what the low becomes when the walk meets the start again. The top middle block has three open neighbours here. Why is it not critical?
9. The start has nothing above it. How many groups does closing it leave?
10. Now use the two rows. How many neighbours can a block have, and how many must be open to leave three groups?
11. Which blocks could still join two of those neighbours? Show `shape`, then step through it. Before each step, ask whether the shape fits.

## Traps

- **Counting three open neighbours as three groups.** Ask whether two of them can still reach each other. Let them run `ring-and-tail`.
- **Forgetting the side the block was reached from.** Ask where the rest of the walk goes when the block closes. Let them run `example-1`.
- **Giving the start a side above it.** Ask where the walk was before its first block. Let them run `root-trap`.
- **Counting any split.** Ask how many groups the question wants. Let them run `example-2`.
- **Recursing down a long row.** Ask how deep the calls go with 100,000 blocks in a row. Let them run `comb-max`.
- **Checking the top row only.** Ask whether the middle of the shape can sit in the bottom row. Let them run `comb-small`.

## Prerequisites

- Connected groups in a grid, and counting them with a flood.
- Depth-first search, and keeping the path in a list instead of using calls.

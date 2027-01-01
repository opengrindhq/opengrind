## Scan the grid once for each letter

Spotting a letter is easy. The hard part is the rule around it: a matching block counts only if no 1 shares an edge with the block.

So every letter needs two tests. Do the nine cells match its shape? And is every cell beside the block a 0?

A first idea is to take the letters one at a time. Walk the grid and list every block that matches H. Then check the cells around each block on the list. Do the same for I, and again for T.

The picture below runs this on the fourth example. Each step is one letter's walk. We draw a blank ring around the grid, to stand for everything outside it.

<figure data-figure="three-walks"></figure>

Every letter that should count is found, so this is correct. But the grid is read three times. In the picture, ten blocks cost thirty reads. With more letters it would be more walks.

Each walk takes time proportional to the grid, so the total is O(m·n) time. The list can grow with the grid too, so it takes O(m·n) space.

## Check each block and its border

A block can match only one letter, because the three shapes are all different. So read it once, compare it with all three, and settle it on the spot. There is nothing to list and no second walk.

Each block is named by its top left corner. For every corner that leaves room for three rows and three columns:

1. Read the nine cells. If they match no letter, move on.
2. If they match, look at the 12 cells beside the block: three on each side. Skip any that fall outside the grid. If none of the others is 1, add one to that letter's count.

Moving a block of fixed size over the whole grid like this is called a sliding window.

The picture below runs it on the same grid. Watch the two blocks that match a letter, the first and the last.

<figure data-figure="one-walk"></figure>

The same 1 plays two parts. It meets the H only at a corner, so the H counts. It shares an edge with the T's block, so the T doesn't.

### Why it's correct

The two tests are the rule from the question, word for word. Every block has one top left corner, and every corner that fits is tried once. So no letter is missed or counted twice.

Three slips come up often:

- **Looking only beside the letter's own 1s.** The T's bottom row has 0s at its ends, and a 1 beside one of those still spoils it. On `touched-t` this slip counts the T, but the answer is `[0, 0, 0]`.
- **Looking at the four corner cells as well.** On `corner-touching-is` this finds no letters, but both I blocks count.
- **Stopping the loops too early.** A grid of 3 rows and 3 columns has exactly one block. On `bare-h` a loop that ends one corner short returns `[0, 0, 0]`, not `[1, 0, 0]`.

### Cost

Each block takes at most nine reads and 12 checks, however big the grid is. There are fewer blocks than cells, so this is O(m·n) time. The largest grid, 300 by 300, has 298 × 298 = 88,804 blocks. We store three counts and one block's cells, which is O(1) space.

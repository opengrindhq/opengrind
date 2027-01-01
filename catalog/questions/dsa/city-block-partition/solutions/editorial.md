## Close each block and count

An open block with many open neighbours looks important, but its neighbours may have another way round. So you can't judge a block by what it touches alone.

Test it directly instead. Close one open block, flood the blocks that are left, and count the groups. If there are exactly three, the block is critical. Then open it again and try the next.

The picture below does this on the first example, one block at each step.

<figure data-figure="close-each"></figure>

It is correct, because it does what the question asks. But each turn goes over the whole grid. With 100,000 blocks in a row, that is up to 200,000 turns of 200,000 blocks each: O(n²) time, far too slow. The space is O(n).

## Depth-first walk with low points

Closing a block cuts off a part only if every way out of that part went through the block. One depth-first walk can check this for every block.

Start at an open block, and always go deeper before trying the next neighbour. Give each block a number when the walk first reaches it. A block first reached from `p` is a child of `p`, and everything reached through that child is the child's part.

When a child is finished, ask one question: can its part get back above `p` without using `p`? To answer it, each block keeps a low, the smallest number its part can get back to. It starts as the block's own number. It falls when the block also touches another one reached earlier, or when a child passes back a smaller low.

If the child's low is less than the number of `p`, the part has a way round. If not, closing `p` cuts that part off. So the groups left without `p` are its cut-off parts, plus one for the side `p` was reached from.

The picture below walks the first example. Each time a block is finished, watch the two cells that are compared.

<figure data-figure="one-walk"></figure>

No block had a second way back there, so every low stayed equal to its number. The next picture has a ring. The top middle block has three open neighbours, yet it is not critical.

<figure data-figure="way-round"></figure>

### The start has no side above it

The start was not reached from anywhere, so its groups are its cut-off parts alone. Adding one for it breaks the test `root-trap`, where closing the start leaves two groups and the count says three.

### Cost

Each block is entered once and has at most three neighbours, so the walk takes O(n) time. The numbers, the lows and the path take O(n) space. The path can hold 200,000 blocks, so the code keeps it in a list: a recursive walk that deep can overflow the call stack. This is Tarjan's low-link algorithm, and it works on any graph.

## Check the shape around each block

The walk never used the fact that there are only two rows. Here that fact does all the work.

A block has at most three neighbours: one on each side, and one across. All open blocks start as one group, so each group left after a closure holds at least one of those neighbours. Three groups therefore need all three neighbours open, and no two of them still joined.

What could still join two? A side neighbour and the block across meet only through the corner between them. The two side neighbours could meet only by passing through the block across, which needs both corners. So if both corners are closed, nothing is joined. If either is open, two groups merge.

That leaves one shape to look for: three open blocks in a row, and across from them closed, open, closed. Check it around every block, in both rows.

<figure data-figure="shape"></figure>

Column 1 is the near miss. The top block there has three open neighbours, but an open corner joins two of them.

The first and last columns can be skipped. A block there has at most two neighbours.

### Cost

Each block needs six characters looked at, so this is O(n) time. It stores only a count, so it is O(1) space. It relies on the two rows; for a taller grid, go back to the walk.

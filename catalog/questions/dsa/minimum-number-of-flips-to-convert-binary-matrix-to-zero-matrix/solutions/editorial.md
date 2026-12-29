## Try every set of presses

A press clears a 1, but it flips the neighbours too. So the obvious plan can undo its own work.

That plan goes through the cells in order and presses every 1 it meets. The picture below runs it on the first example. Watch cell 0: it is cleared at once, then turned back on by a later press.

<figure data-figure="press-each"></figure>

The plan answers -1, though two presses are enough. A cell's own value can't tell you whether to press it. We have to judge a whole group of presses together.

### What a group of presses does

Look at one cell. It ends up changed if it was flipped an odd number of times, and unchanged if it was flipped an even number of times. That gives us two facts:

- **Order doesn't matter.** Only the number of flips counts.
- **Pressing a cell twice does nothing.** The second press undoes the first.

So each cell is pressed once or not at all, and a plan is just a set of cells. A grid has at most nine cells, so there are at most 2⁹ = 512 sets. We can try them all.

### A set of cells as one number

For each set we need the cells it changes. To make that quick, store a set of cells as one number.

Number the cells row by row, so the cell in row `i` and column `j` is cell `i * n + j`. Give cell 0 the worth 1, cell 1 the worth 2, cell 2 the worth 4, and keep doubling. A set of cells is the sum of their worths. A number used this way is called a bitmask: bit `k` says whether cell `k` is in the set.

The picture below works out what each press flips in the first example, as one number each.

<figure data-figure="effects"></figure>

Now two presses combine with XOR. It keeps the bits that are in exactly one of the two numbers. Those are the cells flipped once, and a cell flipped twice drops out.

### Trying the sets

The numbers from 0 to `2^(mn) - 1` are exactly the sets of cells. For each one, XOR the effects of its cells together. The set works when the result equals the number made from the grid's 1s.

The picture below uses the fourth example, `[[1], [0], [0]]`, because three cells have only eight sets. Set 5 is 1 + 4, so it presses cells 0 and 2. Watch each row. A cell with two blue flips comes back to what it was.

<figure data-figure="try-sets"></figure>

The set that works presses cells 1 and 2, and neither of them holds the 1.

### Why it's correct

Any list of presses does the same as the set of cells it presses an odd number of times. That set is never longer than the list. We try every set, so we can't miss the shortest plan.

If no set works, no plan does, and `best` is still -1. In the grid `[[1, 0]]`, for example, every press flips both cells, so they always stay different from each other.

Several sets can work for one grid. In `[[0, 1, 0], [1, 1, 1]]`, the first one found uses 3 presses and a later one uses 1. So don't stop at the first: keep the smallest count.

### Cost

There are `2^(mn)` sets, and each looks at `mn` cells, so this is O(2^(mn) · mn) time. For nine cells that is about 4,600 small steps. The list of effects takes O(mn) space.

Another way is a breadth-first search over grids: start from `mat`, press each cell, and stop at the first all-zero grid. It is correct too. It can stop early, but it has to remember up to `2^(mn)` grids.

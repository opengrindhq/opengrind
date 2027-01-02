## Try every way to fill it

It's tempting to keep placing the biggest square that fits. On 5 rows by 6 columns that gives one square of side 5 and five of side 1: six squares. Starting smaller needs only five.

<figure data-figure="two-fills"></figure>

So no rule tells us the right size up front. We have to try sizes. But where should the next square go? Trying every size at every cell builds the same filling again and again, in different orders.

Look at the lowest empty cell, and the leftmost one if several are level. Some square must cover it.

<figure data-figure="forced-corner"></figure>

That cell is always the bottom-left corner of its square. So the place is settled, and only the size is open.

Now the search is short to write. Find that cell, place a square of each size that fits, and fill the rest the same way. Then go back and try the next size. Making a choice, following it to the end and coming back for another is called backtracking.

The picture below runs it on 2 rows by 3 columns. Watch each branch go down until the rectangle is full.

<figure data-figure="every-tiling"></figure>

### Why nothing is missed

Take any filling. At each step, one of its squares covers the lowest empty cell, and we try that square's size. So some branch builds exactly that filling.

### Cost

Each cell either starts a square or it doesn't, and those starts settle the filling. So there are at most 2^(n × m) fillings, and the time grows like that. Each call in progress keeps its own copy of the board, so space is O((n × m)²) at worst. Already on 5 by 6 the search makes 12,025 calls.

## Fill the lowest gap first

Most of that work can't help. Once one filling with three squares is known, a branch that already holds three can only match it or do worse.

So remember the fewest squares found. Before going on, compare. If the squares in place are already that many, stop the branch. Skipping branches that can't win is called pruning.

It works best when a good answer turns up early. That's why we try the biggest side first: big squares fill the rectangle with few pieces.

There is a smaller saving too. We always fill from the lowest gap, so no square ever hangs over an empty cell. The number of filled rows in each column, `height`, then says all we need. One list is enough: raise it for a square, and lower it again when we come back. The gap starts at the first column with the smallest height. Level columns to its right give the room.

Watch the red circles below. Each is a branch that stopped.

<figure data-figure="stop-early"></figure>

The first branch finds three squares. After that, no branch gets past three, and the one that went down to six squares is gone. At the end every square has been lifted off, so the heights are back to 0.

### Why stopping is safe

Squares are only ever added along a branch. A branch that holds as many squares as the best answer can't end with fewer, so nothing better is lost.

Two shortcuts do lose answers. Keeping only the biggest square gives 6 on 5 by 6, where the answer is 5. Cutting the rectangle in two with straight lines gives 8 on 13 by 11. The answer is 6, because its squares wind around the middle and no straight line separates them.

### Cost

The worst case is still O(2^(n × m)), since nothing promises how many branches stop. In practice most of them do: 5 by 6 drops from 12,025 calls to 167. With sides of at most 13, that is fast enough.

Space is O(n + m): one height for each column, plus the calls in progress. The first branch never needs more squares than the longer side, and no later branch goes deeper.

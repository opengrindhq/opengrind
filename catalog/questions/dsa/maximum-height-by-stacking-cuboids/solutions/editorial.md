## Sort each box's sides, then build stacks from the largest box down

Every box can be turned six ways, and the boxes can go in any order. That is two kinds of choice at once.

The simplest way is to try everything: every set of boxes, in every order, with every turn. It is correct, but each new box multiplies the work. Even 20 boxes are far too many, and we may have 100.

### First, settle the turning

Take two boxes from the first example. The picture below stacks them low, then turns both the same way. Watch which sides meet.

<figure data-figure="same-pair"></figure>

So write every box shortest side first. The smaller box fits when its shortest side is at most the other's shortest, its middle at most the middle, and its longest at most the longest.

Can this test miss a pair that fits some other way? No. Suppose the smaller box fits in some turn.

- Its shortest side is at most the side that meets the larger box's shortest. So the shortest sides fit.
- Two of its sides meet the larger box's two shorter sides. Both are at most the larger box's middle side, so the middle sides fit.
- All of its sides are at most the larger box's longest. So the longest sides fit.

In this test the longest sides meet, so the whole stack can stand with every longest side up. No other turn gives a box more height. The turning is settled, and only the choice of boxes is left.

### Then, build on the box below

Sort the boxes by shortest side, largest first. Break ties by the middle side, then the longest. A box that can hold another now always comes before it, or has the same sides.

Every stack has a box on top. So ask, for each box: how tall is the tallest stack with this one on top? Call it `best[i]`.

Look at the earlier boxes that can hold this one. The new box only has to fit the box right under it, since the ones below are at least as large. So take the largest `best` among them, and add this box's longest side. If no box can hold it, `best[i]` is its longest side alone.

The picture below runs this on the fourth example. Watch the green columns: this box goes on the tallest of them, not on the nearest.

<figure data-figure="best-on-top"></figure>

The answer is the largest `best`, which need not be the last one. Here it is 23, from the longest sides 12, 6 and 5. The very first box is left out.

Building each answer from earlier ones like this is called dynamic programming. The shape is the longest increasing subsequence, with heights added up in place of a count.

### The traps

Leaving the boxes as they were given loses stacks. The picture below does that on `[[2, 2, 5], [5, 3, 2]]`, taking the widest box first.

<figure data-figure="as-given"></figure>

Sorting by shortest side doesn't settle the other two. Skip the middle side in the test, and the first example gives 17, not 15. The box with sides 1, 7, 8 would then sit on the one with sides 3, 5, 9.

Equal sides are allowed. Asking for strictly larger sides turns four 4 × 4 × 4 boxes into a stack of 4, when the answer is 16.

### The cost

Each box looks at all the boxes before it, so the time is O(n²). For 100 boxes that is about 5,000 pairs. The sort takes O(n log n), which is less. The space is O(n), for the sorted copy and `best`.

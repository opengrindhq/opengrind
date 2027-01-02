## Compare every pair of points

The path must visit point `k`, but it can wander on either side of it. Trying every path is hopeless: there can be far too many.

Point `k` itself makes this easier. Every point before it has a smaller x and a smaller y. Every point after it has both larger. The picture below shows the two corners where those points lie.

<figure data-figure="cut-at-k"></figure>

So the path is two separate problems:

- `before[k]`: the most points in a path that ends at point `k`
- `after[k]`: the most points in a path that starts at point `k`

Both count point `k`, so the answer is `before[k] + after[k] - 1`.

To find `before` for any point, ask which point comes just before it. It can be any point strictly lower and further left. Take the longest path ending at one of those, and add 1. If there is no such point, the count is 1.

Going by rising x, those points are already done when we need them. The picture below runs this on the first example. Watch the two points with the same x.

<figure data-figure="before-by-pairs"></figure>

`after` is the same work from the other side, right to left.

<figure data-figure="after-by-pairs"></figure>

### Why it is right

Take the longest path ending at a point, and remove that point. What is left ends at a point lower and further left, and we looked at all of those. The two parts always join up, because each move in both of them rises and they meet at point `k`.

### The traps

- Returning the longest path anywhere ignores `k`. On `[[0, 0], [1, 1], [2, 2], [5, 0], [6, 3]]` with `k = 3`, that gives 4, but the answer is 2.
- Forgetting the `- 1` counts point `k` twice. A single point would give 2.

### The cost

Each point looks at every point on one side of it, so the time is O(n²). With 100,000 points that is about 10 billion comparisons for the two directions, which is too slow. The space is O(n).

## Sweep by x with a tree over y

Each point asks one question: among points further left and lower, what is the largest count? Going by rising x, every point we have stored is already further left. Only "lower" is left to check.

So store the counts by y instead of by point. Sort the distinct y values and give each a rank, from 1. The lower points then hold the ranks below this one, side by side.

Cut the ranks into blocks, and let each block keep the largest count inside it. This is a Fenwick tree, also called a binary indexed tree. The picture below shows which ranks each block covers, and how a read or a change finds its blocks. In code, block `i` covers `i & -i` ranks.

<figure data-figure="blocks"></figure>

For each point, read the blocks below its rank, take the largest count, and add 1. Then give the new count to every block that covers the point's rank.

Points with the same x need care, since neither may come before the other. Read for all of them first, and only then store their counts.

For `after`, sweep from right to left and number the ranks from the highest y down. Now "smaller rank" means "higher", and the same code works. The picture below runs both sweeps.

<figure data-figure="two-sweeps"></figure>

### Why it is right

The blocks read cover every smaller rank once and no others. Everything stored has a smaller x in the first sweep, and a larger x in the second. So each read gives the same largest count that comparing every pair found.

### The trap

Storing a count before reading for the other points with the same x chains points that don't rise. On the first example, (3, 3) would come before (3, 4), and the answer would be 5 instead of 4.

### The cost

Sorting takes O(n log n). A read or a change touches at most about log₂ n blocks, 17 for 100,000 points. So the time is O(n log n). The ranks, the counts and the blocks take O(n) space.

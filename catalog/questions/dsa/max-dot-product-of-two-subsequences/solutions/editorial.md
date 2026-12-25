## Try every chain of pairs

A good score may need several pairs, and taking one pair limits what can come after it. We don't know which pairs to take, or how many.

Every choice is a chain of pairs, and every chain has a last pair. So find the best score ending with each pair, then keep the largest.

Say the last pair is `nums1[i]` with `nums2[j]`. The pair before it must come earlier in both lists. Look at every such pair and take the best score that ends there. If none is above zero, add nothing. Then add the product `nums1[i] × nums2[j]`.

The picture below runs this on the fourth example, `[1, 3, -4]` and `[-2, 5, -1]`. Watch the grey cells: they are every earlier pair, looked at again for each new cell.

<figure data-figure="last-pair"></figure>

It is correct, because every pair gets its turn as the last one. But each cell looks through all the cells up and to the left of it. With 500 numbers in each list, that is more than 15 billion looks. The time is O(n² × m²), for lists of length `n` and `m`. The space is O(n × m), for the grid.

## Fill a table over prefixes

All those looks ask one thing: what is the best score before this pair? So keep that answer ready. Let each cell hold the best score using only a beginning of each list, called a prefix. It no longer matters where that score's last pair was.

Take the last number of each beginning, `x` and `y`. There are three choices:

- Pair `x` with `y`. Add `x × y` to the best score before both, which is the cell up and left. If that score is negative, add nothing and start fresh.
- Leave out `x`. The best score is the cell above.
- Leave out `y`. The best score is the cell to the left.

Keep the largest of the three. The picture below fills the grid for the same example. Watch where each value comes from: a green cell takes its pair, and any other cell copies a neighbour.

<figure data-figure="beginnings"></figure>

The bottom right cell covers both whole lists, so it is the answer. Answering small versions first and reusing them like this is called dynamic programming.

### Why nothing is missed

Could `x` and `y` both be used, but in different pairs? No. Each is the last number of its beginning, so each would have to be in the last pair. That makes them a pair with each other. So the three choices cover every case, and each reads a cell that is already filled.

### The traps

An empty beginning has no score at all, not a score of zero. If the edge cells hold 0, a cell can copy that 0 and choose nothing. On `[5, 6]` and `[-1, -2]` that returns 0, but one pair must be taken, so the answer is -5. The code marks the edge with a number far below any real score.

Adding the earlier score even when it is negative also fails. On the fourth example it drags 15 down to 13, and the answer comes out as 17, not 19.

### Cost

There are `n × m` cells, and each reads three others. So the time is O(n × m), about 250,000 cells at the largest size. The space is O(n × m) for the grid. A row reads only the row above it, so two rows would be enough.

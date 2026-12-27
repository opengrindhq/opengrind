## Try every cut of every run

A good cut scores now and leaves a good row for later. The cut that scores most now may leave a poor row, so we can't judge it at once.

So try them all. Whatever Alice does, the stones left are always a run: stones that stood side by side in the first row. For a run, try each cut, add up its two parts, and keep the lighter one. The cut scores that part's total, plus the most that part can still score later. On a tie, take the better of the two.

The picture below does this for the first example. Watch the first cut of the whole row: it is a tie, and only one of the two parts leads to the best score.

<figure data-figure="every-cut"></figure>

It is correct, because no cut is skipped. The same runs come up again and again, so we keep each run's answer. Totals come from prefix sums, the running totals from the first stone, so one subtraction gives the total of any part.

A row of 500 stones has about 125,000 runs, and each has up to 499 cuts. That makes about 20 million cuts in all: O(n³) time, and O(n²) space for the answers. It is too slow here.

## Runs with running maxima

We need fewer cuts to look at. A tempting shortcut is the most even cut, since it scores the most in this round. The picture below tries it on the stones `[2, 2, 2, 5]`.

<figure data-figure="even-cut"></figure>

The shortcut fails, but look at what the cut did as it moved right. The left part only grew and the right part only shrank. So the cuts of a run fall into two groups. Up to some stone, the left part is lighter and Alice keeps it. From there on, she keeps the right part.

Call a run's **worth** its total plus the most it can still score later. That is what Alice gains by keeping it. It depends only on the run she keeps, not on the row it was cut from.

Now put every worth in a grid, first stone by last stone. The left parts of a run all start at the same stone, so they sit in one row. The right parts all end at the same stone, so they sit in one column. In the picture below, the best score of a run is the largest blue or orange cell. The green cell is the run's own worth.

<figure data-figure="two-groups"></figure>

Each group starts at the diagonal and has no gaps. So we never need to scan it: **keep the largest worth so far along each row, and up each column.** Then one look answers for a whole group. This is a running maximum, one for every first stone and one for every last stone.

The picture below solves the same runs again, with one look for each group. Watch stones 0 to 3: that run is worth 16, but the top grid keeps the 17 before it.

<figure data-figure="running-tops"></figure>

To find where the groups meet, search for the first stone where the left part reaches half of the total. Left totals only grow, so binary search finds it. If the left part is exactly half, that cut is a tie, and the code checks both of its parts.

### Why nothing is missed

Every cut is in one of the groups, and a tie is in both. Each look returns the largest worth in its group, so it covers every cut. Runs are solved from short to long, so every part is ready before it is needed.

Taking only the cuts nearest to half is not enough. On `[5, 3, 2, 1, 12]` the last left part is worth 16, but a shorter one is worth 17.

### Cost

There are about n²/2 runs. Each takes one binary search and at most a few looks, so the time is O(n² log n). For 500 stones, a search takes at most 9 halvings. The grids take O(n²) space. Solving all runs from short to long like this is called interval dynamic programming.

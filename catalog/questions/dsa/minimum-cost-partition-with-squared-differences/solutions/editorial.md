## Layer by layer, try every start

A longer group saves a fee but stretches the gap, and the gap is squared. Where to cut depends on both, so no simple rule finds the cuts.

Look only at the last group. It starts at some index `s` and ends at the index we are on. Everything before `s` is a shorter list, split into one group fewer. Only its cheapest total matters, not how it was split.

So keep one row of totals for each number of groups. Each box holds the cheapest total for the indexes up to that column. To fill it, try every start `s` for the last group:

`total before s + (gap from s to the end)² + fee at s`

The picture below fills both rows for the fourth example. Watch the lower grid: every start tried is one more purple or orange cell.

<figure data-figure="every-start"></figure>

It is correct, because the last group must start somewhere and every start is tried. The answer is the best final box over all rows, not only the last row. Every group pays a fee, so fewer groups can win. On `exactly-k-trap`, one group costs 1 and two cost 100.

Each row looks at about n²/2 cells, and there are up to `k` rows. That is O(k · n²) time. Only two rows are kept, so it is O(n) space. With 1,000 indexes and 1,000 groups, that is about 500 million cells to look at, which is too slow.

## Layer by layer, with a hull of lines

The slow part is trying every start for each end. Most of them could have been ruled out earlier.

Say the last group starts at position `p` and ends at position `x`. Multiply out the square:

`(x − p)² = x² − 2·p·x + p²`

Every start pays the same `x²`, so it can't change which start is cheapest. Leave it out. What remains is `−2·p` times `x`, plus a number that depends only on the start. That is a straight line. A start further right has a larger `p`, so its line falls faster.

The picture below draws three of those lines. The bar under the axis says which one is lowest.

<figure data-figure="three-lines"></figure>

It gives two reasons to forget a start for good:

- **It has been passed.** A later start falls faster. Once it is lower, it stays lower, and the ends only move right.
- **It would never lead.** If a newer start passes the leader before this one can, this one is never the lowest.

Keep the other starts in a queue, in the order they will take the lead. A new start joins at the back, after dropping the ones that can no longer lead. When the second start in the queue is as cheap as the front, the front leaves. Then the front is the cheapest start, and it is the only one we read.

The picture below fills the same boxes this way. Watch the crosses: those are prices nobody has to work out.

<figure data-figure="queue"></figure>

Keeping only the lines that are lowest somewhere is called the convex hull trick.

### Where it goes wrong

Indexes 3 and 4 share a position, so their lines are parallel and never cross. Keep the lower one, whichever came first. Always keeping the earlier one gives 43 on `example-4`, not 42.

The front rule alone is not enough either. If starts that can never lead stay in the queue, they block a cheaper one behind them. On `cheap-middle` that returns 22509, but the answer is 2619.

Compare two crossings by multiplying across, not by dividing. The products reach about 2 × 10¹³, so use 64-bit integers.

### Cost

In one row, each start joins the queue once and leaves at most once. So a row takes O(n) steps, however uneven they are. With up to `k` rows, the time is O(k · n), and the space is O(n).

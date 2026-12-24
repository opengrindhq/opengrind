## Add up the window again for every total

The game can go on for many draws, and there are far too many orders of draws to list. So don't follow whole games. Ask a smaller question about each total: what is the chance that she is ever on it?

She starts on 0, so its chance is 1. She reaches a later total `t` by one last draw, from a total just before it. That earlier total must be at most `max_pts` back. It must also be below `k`, because at `k` or more she has stopped.

From each of those totals, one draw in `max_pts` lands on `t`. The last draw starts from only one of them in any game, so their chances add up. Add them, then divide by `max_pts`.

The picture below fills the boxes from low to high, with `n = 5`, `k = 3` and `max_pts = 4`. Watch the grid: it shows which chances each total adds up.

<figure data-figure="add-again"></figure>

She stops on exactly one total. So the answer adds the chances of the totals from `k` to `n`.

This is dynamic programming: each chance is built from chances already worked out. It is correct, because every box a total needs is filled before it. But each total may add up `max_pts` numbers. That is O(n × max_pts) time and O(n) space. At the limits it means 100 million steps, and nearly all of the additions repeat.

## Keep a sliding window of the chances

Look at two rows of that grid, one above the other. They hold almost the same numbers, so we can keep their sum and only change it.

At most one chance joins the sum, the total just worked out. At most one leaves, the total now more than `max_pts` back. The totals between those two ends form a sliding window: a run of neighbours that moves along the row.

The picture below runs the same example. Watch what each new box does: does it join the sum, or go to the answer?

<figure data-figure="slide"></figure>

### Why it is correct

The sum always holds the totals that one draw can start from, and nothing else. Two rules keep it so.

A total of `k` or more never joins, because no draw starts there. With `n = 5`, `k = 2` and `max_pts = 5`, letting those totals in gives about 1.29 instead of 0.96. No probability is above 1.

A total that is out of reach must leave. With `n = 4`, `k = 4` and `max_pts = 3`, a sum that only grows gives about 0.79 instead of 0.46.

### When the answer is certain

If `k` is 0, she never draws and ends on 0, so the answer is 1.

Otherwise her last draw starts from `k - 1` at most. The highest total she can end on is `k - 1 + max_pts`. If `n` is at least that, she can't go past it, and the answer is 1 again. The code returns early in both cases.

The early return also protects the subtraction. Without it, the loop could run far enough to take out a total that never joined. With `n = 6`, `k = 4` and `max_pts = 1`, that gives 0 instead of 1.

### Cost

Each total takes one division, at most one addition to the sum and at most one subtraction. That is O(n) time. The row of chances takes O(n) space.

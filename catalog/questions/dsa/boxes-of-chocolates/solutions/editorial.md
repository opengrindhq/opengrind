## Try every run

A run that holds many chocolates may leave some over. Adding one more box can fix that, or break it again. So we can't stop at the first run that splits evenly.

The simplest way is to try every run. Fix a start, then take in one box at a time. Each time the total is divisible by `k`, compare it with the best so far. At the end, divide the best total by `k`.

The picture below runs this on the fourth example, `boxes = [10, 2, 5, 15]` with `k = 5`. The grid beside the boxes has a cell for every run: the row is its start, the column its end. Each step fills one cell, and a total that divides evenly turns green.

<figure data-figure="every-run"></figure>

It is correct, because no run is skipped. But 100,000 boxes make about 5 billion runs. That is O(n²) time and O(1) space, which is too slow. We need a way to settle many runs at once.

## Running totals by leftover

Keep one running total from the first box. In `[10, 2, 5, 15]` it goes 10, 12, 17, 32.

Look at the last two boxes, 5 and 15. The total at their end is 32. The total just before them was 12. The run holds what was added in between: 32 − 12 = 20.

Now divide both totals by 5. Each leaves 2 over. Taking one from the other cancels those leftovers, so the 20 divides evenly. With different leftovers, something would remain.

So a run divides evenly exactly when the totals before it and at its end leave the same leftover. If several earlier totals match, we want the smallest, because taking away less leaves more. Boxes never hold a negative number, so running totals never fall. The first total with a leftover is therefore the smallest.

Keep a table from each leftover to the first running total that left it. It starts with leftover 0 and total 0, for runs that start at the first box. For each box:

1. Add it to the running total, and work out the leftover.
2. If the table has that leftover, take the stored total away from the running total. Keep the largest result.
3. If not, store the running total under that leftover.

The picture below runs this on the same boxes. Each row of the grid is now labelled with the leftover before its runs, and each column with the leftover at their end. Watch the last step: two rows match, and the table points at the run that holds more.

<figure data-figure="first-totals"></figure>

A running total like this is called a prefix sum. The table is a hash map, and the leftover is the remainder, `total % k`.

### Why nothing is missed

Every run has one end, and one total just before its start. When we reach that end, a matching total has already been seen, so its leftover is in the table. The table holds the smallest match, which gives the most chocolates for this end. The best over all ends is the answer.

Storing the latest total instead is the common slip. On `boxes = [2, 2, 2, 6]` with `k = 6`, the totals 0, 6 and 12 all leave 0. The latest match gives 12 − 6 = 6, a share of 1. The first gives 12 − 0 = 12, a share of 2.

### Cost

Each box costs one lookup and at most one new entry, which take constant time on average. So this is O(n) time. The table holds one entry for each different leftover. There are at most `k` leftovers and at most `n + 1` totals, so it is O(min(n, k)) space.

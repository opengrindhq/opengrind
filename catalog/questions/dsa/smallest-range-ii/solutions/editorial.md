## Try every cut, rescanning each time

Every number has two choices, so `n` numbers have 2ⁿ sets of choices. That is far too many to try. We need a reason to skip most of them.

Take two numbers, 7 and 12, with `k = 4`. Should the smaller one ever go down while the larger one goes up? The picture below tries that, then swaps the two directions.

<figure data-figure="swap-directions"></figure>

The swapped pair always lands inside the band the first pair made. So a swap never makes the spread worse. Keep swapping, and every number that goes up ends up at or below every number that goes down.

So sort the numbers. Some of the smallest go up, and all the rest go down. The place where the direction changes is the cut. With `n` numbers there are only `n - 1` cuts, plus one more case: no cut, where all the numbers move the same way. Then the spread doesn't change.

The picture below tries each cut on `nums = [12, 7, 16, 5, 14, 9]`, with `k = 4`. Watch the shaded band, which is the spread.

<figure data-figure="every-cut"></figure>

The smallest spread is 5, with three numbers going up. But every cut moves and scans all `n` numbers. That is O(n²) time and O(n) space. For 10,000 numbers it takes about 100 million steps.

## Sort, then check each cut in one pass

Most of that scan is wasted. Numbers that move the same way stay in order. So each group's lowest and highest results come from its two end numbers.

Two groups have four ends:

- The raised group runs from the smallest number plus `k` to the last raised number plus `k`.
- The lowered group runs from the first lowered number minus `k` to the largest number minus `k`.

The lowest result is the smaller of the two bottoms. The highest is the larger of the two tops. In the picture below, each group is a block. Watch which block holds the lowest and highest results as the cut moves right.

<figure data-figure="four-ends"></figure>

The bottom of the blue block and the top of the orange one never move. Each new cut needs only two new sums, one on each side of it. This is a greedy choice: the swap showed that one cut is enough, so we never look at any other set of choices.

### Where it goes wrong

The lowest result has two candidates. It is easy to look only at the first lowered number and forget the smallest number, raised. On `nums = [0, 10, 20]` with `k = 2`, that mistake returns 0. The answer is 16.

No cut must be counted too. On `nums = [1, 2, 3]` with `k = 10`, every cut pushes the groups far apart. Moving all three the same way keeps the spread at 2, which is the answer.

### Cost

Sorting takes O(n log n) time. The pass after it does constant work at each of the `n - 1` cuts, so sorting decides the total: O(n log n). The sorted copy takes O(n) space.

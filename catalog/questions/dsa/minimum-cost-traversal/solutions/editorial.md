## Try every walk

Each index looks like a small choice: take the cheaper value. But a switch costs extra, and it changes which array you stand on for every index after it. A pick that looks expensive now may pay off later.

So start by trying everything. Call one full set of picks a walk. At each index, pick from `a`, then from `b`, and carry on to the end each time. Keep the smallest total.

The picture below does this on the first example. Three indexes make eight walks. Each row of the table is one way to pick the first two values, `now on` is the array you then stand on, and `paid so far` is what those two picks cost. At the last step, compare the red rows with the ones above them.

<figure data-figure="every-walk"></figure>

No walk is missed, so the answer is right. But every extra index doubles the number of walks. That is O(2^n) time, hopeless for 100,000 indexes. The space is O(n), for the walk being tried.

The last step shows what is wasted. The walks `a, a` and `b, a` both stand on `a` at index 1. From there they have the same choices at the same prices. The one that has paid more can never catch up, so there was no need to finish it.

## Two running totals

Could we keep just one walk, and do whatever is cheaper at each index? The picture below tries that rule on the fourth example.

<figure data-figure="one-total"></figure>

It pays 26, but 22 is possible. At index 1 the rule stood on `b`, which was cheaper at that point. It dropped the walk on `a`, and that was the one to keep. The two walks stand on different arrays, so they have different costs ahead, and we can't tell yet which will win.

So keep one walk for each array: **the cheapest total that ends on `a`, and the cheapest that ends on `b`.** Any other walk stands on the same array as one of these two and has paid at least as much.

There are only two ways into `a` at the next index:

- **Stay:** the old total for `a`.
- **Switch:** the old total for `b`, plus `b_to_a`.

Take the smaller, then add `a[i]`. The total for `b` works the same way, with `a_to_b`. At the end, the answer is the smaller of the two totals.

The picture below runs this on the same example. Watch the total for `a`. It is the higher one up to index 2, and it still wins.

<figure data-figure="two-totals"></figure>

Being on `a` or on `b` is called a state. Carrying the best total for each state from one index to the next is dynamic programming.

### Why nothing is missed

Every walk ends on one of the two arrays, and it got there by staying or by switching. Both ways in are weighed, from totals that were already the smallest. So each new total is the smallest too.

Work out all four ways in before you replace either total. If `best_a` is replaced first, `switch_to_b` reads the new value, which already includes `a[i]`. That walk then pays for two values at index `i`. On the first example that mistake returns 8, not 7.

### Cost

Each index does the same few steps, so this is O(n) time. Only the last two totals are ever read, so it is O(1) extra space.

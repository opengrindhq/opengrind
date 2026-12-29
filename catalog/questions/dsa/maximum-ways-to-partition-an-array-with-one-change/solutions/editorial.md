## Recount after every change

One change can break some split points and fix others, and we don't know which change helps most.

A split point `p` works when its left sum, the sum of the first `p` numbers, is half the total. So counting the split points of one array is easy: add up from the left, and compare each left sum with half the total.

The simplest way is to do that for every array we can make. Count once with no change. Then set each number to `k` in turn, and count again.

The picture below runs this on the fourth example. Each step changes one number and fills one row of the grid. A green sum is half of its row's total.

<figure data-figure="recount"></figure>

This is correct, because every change is tried. But each of the `n` changes adds up `n` numbers again, so it takes O(n²) time. For 100,000 numbers that is 10 billion additions. It takes O(n) space for the changed array and its sums.

## Sweep with two tallies

Most of that adding gives sums we already had. Watch the two rows of sums in the next picture. Which ones move when a number changes?

<figure data-figure="what-moves"></figure>

A left sum that stops before the changed number stays the same. Every other sum includes it, so they all move by one amount, `delta = k - nums[i]`. The total moves by `delta` too.

So we never need the new sums. We can work out which old sums will match. After the change, each side needs half of the new total, `(total + delta) / 2`:

- **Split points before the change** keep their sums. Look for `(total + delta) / 2`.
- **Split points after the change** will gain `delta`. Look for the same number less `delta`, which is `(total - delta) / 2`.

A left sum like this, kept for every position, is called a prefix sum. To count matches in one step, keep two hash maps from a left sum to how many split points have it. One, `behind`, holds the split points before the change. The other, `ahead`, holds the rest.

The change moves from left to right. When it goes from position `i - 1` to `i`, only split point `i` crosses from `ahead` to `behind`. Watch the blue part of the grid grow by one cell a row, and the green cells land where the first grid had them.

<figure data-figure="sweep"></figure>

### Why it's correct

For each change, every split point is in exactly one map, and each map is asked for the one old sum that ends up at half the new total. So the matches are exactly the split points that work. `best` starts at the count with no change, since changing nothing is allowed.

The trap is asking both maps for the same number. On `nums = [1, 0]` with `k = 2`, that returns 1. Changing the 1 gives `[2, 0]` and changing the 0 gives `[1, 2]`, so the answer is 0.

An odd new total can't be shared equally, so that change gets no lookup. Rounding the half down instead would count split points that don't work.

### Cost

Adding up the sums is one pass, and the sweep is another. Each change moves one split point and does at most two lookups, so this is O(n) time. The sums and the two maps take O(n) space.

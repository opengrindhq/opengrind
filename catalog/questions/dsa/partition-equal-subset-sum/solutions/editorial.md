## Try every split

A list can be split into two groups in a huge number of ways, and most of them don't match.

One thing is known before we look at any group. Both totals are equal, so each is half of the whole. An odd total has no whole half, so the answer is `false` at once. Otherwise we only need one group that makes half. The numbers left out make the other half.

So take the numbers one at a time. Each one goes in the group or stays out, and trying both choices for every number misses nothing.

The picture below does this for `[1, 3, 3, 5]`, where half is 6. A line that says +0 leaves the number out. A red circle went past 6, or ran out of numbers. Watch for the two orange circles.

<figure data-figure="splits"></figure>

Both orange circles say 4, with only the 5 left to decide. One route put in the first 3, the other route the second 3. The rest of the search can't tell them apart, but its work is done twice.

With `n` numbers there can be 2ⁿ groups. That is O(2ⁿ) time, and O(n) space for the calls in progress. In the worst case, 200 numbers would never finish.

## Table of reachable sums

Once the same numbers are decided, what comes next depends only on the group's sum, not on which numbers made it. So keep the sums, not the groups. The whole total is at most 20,000, so half is at most 10,000. That caps how many sums there are to keep.

The picture below builds one row for each number. A blue mark is copied down, because the new number can stay out. An arrow adds the new number to a mark above, because it can go in. A purple mark is a sum made for the first time.

<figure data-figure="sums"></figure>

Watch the second 3. It lands on a sum that was already marked, and one mark covers both ways. The tree above worked that case out twice.

This is dynamic programming, and this shape of it is called subset sum, or 0/1 knapsack: each number is used once or not at all.

### One row is enough

Each row only reads the row above it. So we can keep a single row, `reach`, and update it in place. For a number `x`, sum `s` becomes reachable when `s - x` already was.

Now the order matters. The picture below uses a smaller list, `[1, 7]`, with target 4. It visits the sums from the target down.

<figure data-figure="down"></figure>

Each step reads a smaller sum, which this number hasn't touched yet. So the mark it reads came only from earlier numbers.

Going from small to large breaks that. The next picture runs it on the same list.

<figure data-figure="up"></figure>

The single 1 is counted four times, so the code says `true`. The right answer is `false`.

### Why it's correct

After each number, a sum is marked exactly when some group of the numbers so far makes it. Every such group either leaves the new number out, so its mark is already there, or puts it in, so `s - x` was marked before. After the last number, the target's mark is the answer.

The loop must include `s = x` itself. Stopping one short misses a number that is a whole group alone, as in `[7, 7]`.

An even total is not enough either. `[2, 4, 100]` adds up to 106, but no group makes 53.

### Cost

Let S be half the total. Each of the `n` numbers visits at most S sums, so the time is O(n · S). That is at most 200 × 10,000, or two million steps. One row of S + 1 marks is O(S) space.

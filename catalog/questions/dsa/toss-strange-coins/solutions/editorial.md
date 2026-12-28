## Count heads one coin at a time

One head among three coins can come from any of the three. Each case has its own chance, so we can't work out one and multiply by three.

The simplest way is to list every way the coins can land. The chance of one way is the product of its coins. Take coins with chances 0.5, 0.2 and 0.5. Heads, tails, tails has chance 0.5 × 0.8 × 0.5 = 0.2. Add up the ways with the right number of heads.

The picture below grows that list one coin at a time. Watch the number of heads in each circle.

<figure data-figure="outcomes"></figure>

Each coin doubles the list, so `n` coins land in 2ⁿ ways. With 1,000 coins that would never finish.

### Only the count matters

The next coin doesn't care which coins landed heads before it. It only changes how many there are. So all the ways with the same count can share one box, and their chances add up. For `n` coins that is `n + 1` boxes in place of 2ⁿ.

Call the boxes `dp`, where `dp[j]` is the chance of exactly `j` heads so far. When a coin with chance `p` is added, `j` heads can happen in two ways:

- We already had `j` heads, and this coin lands tails. That is `dp[j] × (1 - p)`.
- We had `j - 1` heads, and this coin lands heads. That is `dp[j - 1] × p`.

The picture below fills one row for each coin. Before each step, find the blue box and the orange box, and work out the sum yourself.

<figure data-figure="table"></figure>

Building each answer from the answers to smaller cases is called dynamic programming.

### One row is enough

Each row only reads the row above it. So we can keep one row and write over it. Now the order matters, because a box reads its left neighbour.

The next picture uses two fair coins and goes from low counts to high. Watch the box for two heads after the first coin.

<figure data-figure="low-to-high"></figure>

One coin seemed to give two heads. The left box had already been changed by this coin, so the coin was counted twice. The answer came out as 0.25, and it should be 0.5.

Go from high counts to low instead. Each box then reads a neighbour that this coin hasn't reached yet.

<figure data-figure="high-to-low"></figure>

The box for zero heads has no left neighbour. It is written last, with `dp[0] × (1 - p)`. Leave that line out and it stays at 1, so `prob = [0.2, 0.7]` with `target = 0` returns 1. The answer is 0.24.

### Why it's correct

The new coin lands tails or heads, never both. So the two ways to reach `j` heads don't overlap, and there is no third way. Coins don't affect each other, so each way's chance is a product. If the row was right before a coin, it is right after it. It starts right: with no coins, zero heads is certain.

### Cost

Each of the `n` coins updates `n` boxes and does constant work on each. That is O(n²) time, about a million updates for 1,000 coins. The row has `n + 1` boxes, so the space is O(n).

Boxes past `target` never reach the answer, because a box only reads itself and the one on its left. Stopping at `target` cuts the time to O(n · target) and the space to O(target).

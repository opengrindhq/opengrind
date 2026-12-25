## Two rules for each pair

A pair must pass two rules, and they look at different things. One is about the values, the other about the positions.

- **The value rule:** `nums[i]` and `nums[j]` are equal.
- **The product rule:** `i * j` is a multiple of `k`, so dividing it by `k` leaves remainder 0.

It is tempting to look for a shortcut first. Count the pairs before you do. A list of 100 values has 100 × 99 / 2 = 4,950 pairs. Each one needs a comparison, a multiplication and a remainder. That is almost no work, so the brute force is the answer here: take each pair once and apply both rules.

The outer loop picks position `i`. The inner loop picks each later position `j`. Add one to the count when both rules pass.

The picture below runs this on the first example, `nums = [6, 2, 6, 2, 2]` with `k = 2`. The grid has one cell for every pair, and each step writes that pair's product in its cell. Watch positions 1 and 3. Both hold 2, but their product is 3, so the cell turns red.

<figure data-figure="both-rules"></figure>

Now look at the top row. Position 0 makes every product 0, and 0 is a multiple of every `k`. So a pair that starts at position 0 needs only equal values.

### Why the count is exact

Two different positions have one order with `i < j`. So each pair gets exactly one cell, and the loops visit every cell. A cell turns green only when both rules pass. No pair is missed, and none is counted twice.

### Ways to miscount

**Forgetting the product rule.** In the test `two-equal-no-multiple`, the list is `[1, 2, 2]` and `k` is 3. The two 2s are equal, but their positions multiply to 2. The answer is 0, and a count of equal values gives 1.

**Using the gap in place of the product.** The gap `j - i` also comes from the two positions, but it is a different number. The picture below runs this wrong version on the test `gap-trap`, where all three pairs should count.

<figure data-figure="gap-instead"></figure>

**Starting `j` at `i`.** That pairs a position with itself. The test `single-entry` has one value, so it has no pairs and the answer is 0. This mistake returns 1.

### Cost

A list of `n` values has `n * (n - 1) / 2` pairs, and each takes constant time. So this is O(n²) time. It stores only the count and a few numbers, so it is O(1) space.

On a much longer list, we could first group the positions by value and pair up only equal ones. That skips every pair that fails the value rule. When all the values are equal it skips nothing, so the worst case is still O(n²).

## Merge the multiples with a heap

One coin is easy: the kth multiple of 25 is `25 × k`. With several coins, their multiples mix, and some are shared. So no simple formula gives the kth amount.

The direct way is to produce the amounts in order. Each coin has its own rising row of multiples. The next amount is always the smallest of the multiples that come next in each row.

A min-heap keeps those next multiples and hands over the smallest. We then put back that coin's following multiple. An amount that two coins share comes out twice in a row, so count it only the first time.

The picture below runs this on the fourth example, with coins 4, 6 and 3. Watch 6 come out twice.

<figure data-figure="merge"></figure>

It is correct, because nothing still in the heap is smaller than what it hands over. With `n` coins, one amount can take up to `n` pops. So the cost is O(k × n × log n) time and O(n) space. With `k` near 2 billion, that is far too slow.

## Inclusion-exclusion with a binary search on the answer

Turn the question around. Don't ask for the kth amount. Pick a limit and ask how many amounts there are up to it.

For one coin that is a single division: up to 12 there are `12 / 4 = 3` multiples of 4. For several coins, adding the divisions counts shared amounts more than once. The picture below brings the coins in one at a time and repairs the count after each.

<figure data-figure="one-count"></figure>

Two coins share the multiples of their lowest common multiple (LCM), the smallest number both divide. For 4 and 6 that is 12, not their product 24.

The repairs follow one rule, for any number of coins. When a coin joins, add its own multiples. Then cancel the amounts it shares with the earlier coins. Those are counted by the same groups as before, each with the new coin added and the sign flipped. The picture below builds every group this way.

<figure data-figure="build-groups"></figure>

So a group with an odd number of coins is added, and a group with an even number is taken away. This is called inclusion-exclusion. The count up to a limit `x` is the sum of `sign × (x / LCM)` over all groups, each division rounded down.

Now use the count to find the answer. A larger limit never has a smaller count. Watch where the columns first reach the top of the orange band.

<figure data-figure="count-grows"></figure>

We want the first limit whose count reaches `k`. Keep `low` and `high` with the answer between them. The smallest coin alone makes `k` amounts by `k` times its value, so start `high` there. Count at the middle limit, `mid`, and drop one side:

- If the count reaches `k`, the answer is `mid` or less. Move `high` onto `mid`.
- If it doesn't, the answer is above `mid`. Move `low` to `mid + 1`.

Halving a range of possible answers like this is called binary search on the answer.

<figure data-figure="halve-limits"></figure>

### Why the answer can be made

The count goes up only at an amount some coin makes. The answer is the first limit where the count reaches `k`, so the count went up there.

That is why we can't stop as soon as a count equals `k`. In the picture above, limit 14 already counts 6, but no coin makes 14. Stopping there fails the fourth example.

### Where the count goes wrong

Without the corrections, coins 2 and 4 count the amount 4 twice. On `nested-multiples` the search then returns 4 instead of 6. With products in place of LCMs, coins 2 and 4 take away multiples of 8 and miss that 4 is shared. That returns 4 as well.

### Cost

With `n` coins there are `2^n - 1` groups, at most 32,767. Each count goes through them once. The search halves a range of `k × min(coins)` limits, at most 50 billion, so it counts about 36 times. That is O(2^n × log(k × min(coins))) time. The groups take O(2^n) space.

An LCM above the first `high` can never fit under a limit, so the code drops those groups before it searches.

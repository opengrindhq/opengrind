## Try every block and every value

One shift moves every value in the block. It can turn other values into `k`, but it also spoils any `k` already inside. So the block that reaches the most useful values may not be the best one.

The picture below makes one shift on `[5, 1, 1, 5, 1, 1]` with `k = 5`. Step through it and count what is won and lost.

<figure data-figure="one-shift"></figure>

One shift can turn only one value into `k`, since `x` is the same for the whole block. Call it the value we aim at. The block then leaves:

copies of `k` outside the block + copies of that value inside it

The simplest way is to try every block. For each one, count the values it holds and work out that sum for every other value in the list.

The picture below takes one start at a time. Each row holds all the blocks from that start, and its last cell keeps the best count among them.

<figure data-figure="every-block"></figure>

It is correct, because no block and no value is skipped. But 100,000 positions make about 5 billion blocks, and each one is checked against every value. With `D` different values, that is O(n² · D) time, which is far too slow. The counts take O(V) space, where `V` is the largest value.

## Best block for each value

Stop counting the whole list for each block. **Count only what the block changes.** Fix the value we aim at, and give every position a score:

- +1 if it holds that value, because the shift turns it into `k`
- -1 if it holds `k`, because the shift spoils it
- 0 for anything else

A block's gain is the sum of its scores. We want the block with the largest gain, and one walk along the list finds it.

Keep `current`, the best gain of any block that ends here. Add each score to it. If it would fall below 0, leave it at 0: a new block starting at the next position does better. `best_gain` remembers the largest value seen.

The picture below aims at the 1s in the same list. Watch the two 5s. The first is dropped, and the second is carried.

<figure data-figure="scan"></figure>

This is Kadane's algorithm, the standard way to find the block with the largest sum.

We can't tell which value is best to aim at, so we scan once for each value in the list. The next picture does that on `[4, 4, 1, 3, 4, 1]` with `k = 3`.

<figure data-figure="every-value"></figure>

The answer is the copies of `k` we began with plus the best gain. The gain starts at 0, because `x` may be 0 and change nothing.

### Why nothing is missed

Every useful shift turns some value in the list into `k`, and that value gets its own scan. Every block ends somewhere, and the scan knows the best gain for each end.

Carrying the earlier positions is right while their gain is above 0, since they help any block that goes on. At 0 they no longer matter, and below 0 they only hurt.

### Mistakes the tests catch

**Counting a value everywhere.** On `[1, 5, 1, 1]` with `k = 5`, adding all three 1s to the one 5 gives 4. But no block reaches all the 1s without spoiling the 5. The answer is 3.

**Dropping the block at every `k`.** On `[5, 1, 1, 5, 1, 1]` that gives 4. Crossing the second 5 costs one and reaches two more 1s, so the answer is 5.

### Cost

We make at most `D` scans of `n` positions. That is O(n · D) time, and `D` is never more than 50 here. Keeping track of which values appear takes O(V) space.

## Try every split

Each operation offers two choices, left or right, and the better one depends on values you haven't reached yet.

The order of the takes doesn't matter, though. Only two numbers do: how many values come from the left, and how many from the right. So fix the left count, then take from the right until the sum reaches or passes `x`. Try every left count, and keep the fewest takes that hit `x` exactly.

The picture below runs this on `nums = [3, 7, 1, 4, 5, 9]` with `x = 19`. The grid has a cell for every block that could be left over: its row is where the block starts, its column where it ends. Each step settles one row.

<figure data-figure="every-split"></figure>

It is correct, because every split is tried or ruled out. But each left count adds up the right side again from nothing. With 100,000 values that can take about 5 billion additions. The time is O(n²). The space is O(n), for the sums from the left.

## Longest middle block that matches

The insight: whatever you take from the ends, one block stays in the middle. The takes sum to `x` exactly when that block sums to `total − x`. Fewer takes means a longer block. So look for the longest block with that sum, the target.

A block is easier to search for than two ends, because it is in one piece. Keep a window, the block from `left` to `right`, and its running sum. Take in one value on the right. While the sum is over the target, drop the left value. If the sum now equals the target, record the length.

In the picture below, watch the window reach 10 twice. The second match is longer. Then the 9 arrives, and three values leave one after another.

<figure data-figure="window"></figure>

A window that grows on the right and shrinks on the left like this is called a sliding window. The longest match has 3 values out of 6, so the answer is 6 − 3 = 3 takes.

### Why nothing is missed

Both moves are safe because every value is positive.

- **Dropping the left value.** The window is over the target. The same start with a later end sums to even more, so that start is finished.
- **Moving on to the next value.** The window is at or under the target. Any later start with the same end sums to less, so it can't be a longer match.

This breaks if a value can be negative. A longer block could then sum to less, and a start dropped early might still have matched.

### The traps

Drop values in a loop, not once. A big value can push several others out. The picture below drops one at most, on `nums = [1, 1, 3]` with `x = 2`.

<figure data-figure="drop-one"></figure>

An empty block counts too. When `x` is the whole sum, the target is 0 and every value must go. So `best` starts at −1, which means no match, and 0 is a real length. The picture below shows it on `nums = [2, 3]` with `x = 5`.

<figure data-figure="take-all"></figure>

When `x` is more than the whole sum, the target is negative. No block can match it, so return −1 before the loop starts.

### Cost

There is a loop inside a loop, but `left` never moves back. Each value comes into the window once and leaves at most once. That is at most `2n` moves, so the time is O(n). Only the two ends, the sums and the best length are kept, so the space is O(1).

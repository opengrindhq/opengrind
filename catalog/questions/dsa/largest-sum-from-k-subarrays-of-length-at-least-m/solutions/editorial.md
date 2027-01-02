## Try every start for the last subarray

The subarrays compete for room. In the first example, the subarray with the largest sum is the whole array, which adds up to 9. Take it, and there is no room for a second one. So we can't pick the best subarray first and then look for the next.

Look at the last chosen subarray instead. Say it starts right after the first `s` elements. Everything chosen before it must fit inside those `s` elements, with one subarray less. That is the same question on a shorter array.

So fill a grid. The box in row `j` and column `i` holds the best total of exactly `j` subarrays inside the first `i` elements. There are two choices for each box:

- No subarray ends at element `i`. Then the box equals the one on its left.
- The last subarray ends at element `i`. Then try every start that leaves it at least `m` elements.

To add up a subarray quickly, keep the sum so far at every position. These are called prefix sums. The elements after the first `s`, up to element `i`, sum to `pre[i] - pre[s]`.

Step through the picture on the fourth example, `nums = [2, -1, -2, 8, -4, 5]` with `k = 2` and `m = 2`. The upper grid fills one box per step, and the lower grids keep every try behind it.

<figure data-figure="every-start"></figure>

It is correct, because every choice has a last subarray, and we tried every place it can end and start. A box that can't hold `j` subarrays must be minus infinity, not 0. Otherwise an impossible choice beats every negative total. On `nums = [-3, -3, -3, -3]` with `k = 2` and `m = 2`, that mistake returns 0 instead of -12.

Each of the `n * k` boxes tries up to `n` starts, so this is O(n² · k) time. With 2,000 elements and `k = 2000`, that is over a billion tries. The grid takes O(n · k) space.

## Best earlier start for each count

Compare two neighbouring rows of tries in the picture above. Every old try changed by the same amount, the element that joined. So the order of the old starts never changes. A start that is behind now stays behind at every later end.

Split a try into two parts to see why. A try is `total before s + pre[i] - pre[s]`. Only `pre[i]` depends on the end. The rest, `total before s - pre[s]`, belongs to the start alone. Call it what the start is worth.

So for each count we keep one number: the worth of the best start so far. When the end moves one element on, exactly one new start becomes long enough, the one `m` back. Work out its worth, keep the larger, and add `pre[i]`.

The picture below fills the same grid in this way. Watch the lower grid. Each start is worked out once, and the start that loses is crossed out for good.

<figure data-figure="best-start"></figure>

In the last step, the sum so far is 8 and the best start is worth 2, which makes 10.

### Why nothing is missed

Every allowed start has its worth compared once, as soon as it is `m` elements behind the end. All later ends add the same number to every start, so only the best one can ever win. Filling the boxes of one column needs only columns already filled. Building answers from smaller answers like this is called dynamic programming.

The new start must be exactly `m` back. Letting in the start one element closer makes subarrays that are too short. On the fourth example that returns 13 instead of 10.

Read row `k` at the end, not the best of all rows. With `nums = [-5, -1, -3]`, `k = 2` and `m = 1`, one subarray alone would give -1. Exactly two give -4.

### Cost

There are `n` ends and at most `k` counts, with constant work for each pair. That is O(n · k) time, at most 4 million steps here.

The code keeps only the last `m + 1` columns of the picture, because a new start reads the totals from `m` elements back. In the code each of them is a row, `rows[i % w]`. Together they hold about `2n` numbers at most, since `k * m` is at most `n`. With the prefix sums, the space is O(n).

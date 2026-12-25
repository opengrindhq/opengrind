## Check every subarray

A subarray can look lopsided for a long time and then even out. In `[1, 1, 1, 0, 0, 0]` the whole array only balances at its very last value. So we can't give up on a start early.

The simplest way is to try them all. For every start and every end, count the ones inside. The subarray is balanced when the ones are exactly half its length.

The picture below runs this on `[1, 0, 0, 1]`. The grid has a cell for every subarray: the row is its start, the column its end. A cell where half the values are ones turns green.

<figure data-figure="every-subarray"></figure>

It is correct, because no subarray is skipped. But 5,000 values make about 12.5 million subarrays, and each check reads its values again. That is about 21 billion reads: O(n³) time and O(1) space.

Carrying the number of ones from one end to the next saves the rereading. That is still O(n²), one step for each subarray. To do better, we must count many subarrays at once.

## Count earlier points with the same balance

Only the difference between ones and zeros matters. Call it the balance: add 1 for each `1`, subtract 1 for each `0`, going from the front of the array.

Draw the balance as a line. When it comes back to a height it had before, the ups and downs in between cancel out. So the values in between hold as many ones as zeros. The picture below runs this on the first example, `[0, 1, 1, 0, 1]`. Watch the fourth value: two earlier points are that high, so two balanced subarrays end there.

<figure data-figure="same-height"></figure>

So the question at each value is only this: how many earlier points had the same balance? Looking back along the line would cost O(n) each time. A table can answer at once, if it keeps how many times each balance came up. It starts with 0 counted once, for the front.

For each value:

1. Update the balance.
2. Add the number of times the table has this balance to the count.
3. Count this balance in the table.

<figure data-figure="one-look"></figure>

A running sum like this balance is called a prefix sum, and the table is a hash map.

### Why nothing is missed

Every balanced subarray goes up as often as it goes down. So the balance at its end equals the balance just before its start, and that earlier point is already in the table. It is counted once, at its end. Two different heights never have a balanced subarray between them, so nothing extra is counted.

### Two mistakes to avoid

The first is starting with an empty table. Then every balanced subarray that begins at the first value is lost. The picture below shows it on `[1, 0, 0, 1]`.

<figure data-figure="front-missing"></figure>

The second is asking only whether a balance was seen, and adding 1. On `[1, 0, 1, 0, 1, 0]` that returns 5, but the answer is 9.

<figure data-figure="one-each"></figure>

### Cost

Each value costs one lookup and one update, which take constant time on average. So this is O(n) time. The table can hold up to `n + 1` different balances, when every value is the same, so it is O(n) space.

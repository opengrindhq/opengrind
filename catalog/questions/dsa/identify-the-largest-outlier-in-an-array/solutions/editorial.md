## Try every pair as sum element and outlier

The list doesn't say which element plays which role. Any element could be the outlier, and we can't test one until we know the sum element too.

The simplest way is to try every pair of positions. Call one element the sum element and the other the outlier. All the others are then special numbers, so they must add up to the sum element. Keep the largest outlier that passes.

Adding up the others is quick. Take the two chosen numbers off the total of the whole list, and what is left is their sum.

The picture below runs this on `nums = [3, 2, 1, 0]`. Each step tests one cell of the grid.

<figure data-figure="every-pair"></figure>

The only pair that works has sum element 3 and outlier 0, because 2 + 1 = 3. Note that 3 is the largest number here, but it can't be the outlier.

This is correct, because no pair is skipped. But 100,000 numbers make about 10 billion pairs. That is O(n²) time and O(1) space, which is too slow.

## Count values and check each candidate sum

The special numbers add up to the sum element. So the total holds the sum element's value twice, plus the outlier:

`total = 2 × sum element + outlier`

Pick a sum element, and only one outlier is possible: `total - 2 × sum element`. We don't need to test the others. We only ask whether that value is in the list.

To answer quickly, first count how often each value appears, in a table from value to count. A table that finds an entry by its key like this is called a hash map. Then try each different value once as the sum element.

The picture below runs this on the same list. Watch the grid: one look-up now settles a whole row.

<figure data-figure="one-outlier"></figure>

Four look-ups replaced twelve tests.

### When both roles have the same value

At sum element 2, the value left for the outlier was also 2. The list has only one 2, and one element can't play both roles. Skip this check, and the code returns 2 on this list instead of 0.

Refusing every equal value is wrong too. In `[0, 3, -1, 2, 2]` there are two 2s, so each can take one role. The picture below runs this list.

<figure data-figure="shared-value"></figure>

So when the two values are equal, the count must be at least two.

### Why nothing is missed

Whatever the true roles are, the sum element's value gets its turn. The total then leaves exactly that outlier. And every outlier we accept is real: the others must add up to the sum element, or the total would be different.

Several outliers may work, so keep the largest. In `[-3, -1, 0, -2, 5]`, sum element -3 leaves 5, and later 0 leaves -1. We keep 5. Start with no answer rather than 0: for `[5, 5, -4]` the answer is -4.

### Cost

One pass counts the numbers, and one pass tries each different value. A look-up takes constant time on average, so this is O(n) time. The table holds at most one entry for each number, so it is O(n) space.

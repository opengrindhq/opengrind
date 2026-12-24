## Check every subarray

One run of zeros hides many subarrays. Three zeros in a row hold six of them: three of length 1, two of length 2 and one of length 3. We have to count them all without listing them all.

First, the simple way. Pick a start and read to the right. Each zero read ends one more all-zero subarray. At the first number that isn't zero, stop, because every longer subarray from this start holds that number too.

The picture below runs this on `nums = [0, 0, 8, 0, 0, 0]`. The grid has a cell for every subarray: row is where it starts, column is where it ends. Each step settles one row.

<figure data-figure="every-start"></figure>

The answer is 9, and it is correct because every start is tried. But look at the last three rows. They read the same zeros again and again. With 100,000 zeros, that is about 5 billion reads. This is O(n²) time and O(1) space, which is too slow.

## Running consecutive zero streak

Count the subarrays by where they end instead of where they start. How many all-zero subarrays end at one particular zero?

They can start at that zero, at the zero before it, and so on, back to the start of the run. So there are exactly as many as there are zeros in a row ending here. Call that number the streak.

There is no need to look back to find it. Another zero makes the streak one longer. Any other number sets it to 0. Each time we read a zero, we add the streak to the total.

The picture below runs this on the same list. Watch the grid: each step now settles a whole column. The green cells in it are as many as the streak is long.

<figure data-figure="streak-walk"></figure>

This is a single scan with a running count. The streak carries what we need from the numbers already read, so none is read twice.

### Why nothing is missed

Every subarray ends at exactly one position, so it sits in exactly one column. Each column adds its all-zero subarrays and nothing else. So none is missed and none is counted twice.

The streak must drop to 0 at a number that isn't zero. Without that, the list above gives 15 instead of 9, because the second run carries on from the first.

### Counting a whole run at once

A run of `k` zeros adds `1 + 2 + ... + k`, which is `k × (k + 1) / 2`. You can add that when a run ends, but a run may end because the list does. On `nums = [1, 0, 0]`, code that adds only at a number that isn't zero returns 0. The answer is 3. Adding the streak at each zero avoids this last step.

### Cost

Each number is read once with constant work, so this takes O(n) time. Only the streak and the total are stored, so it takes O(1) space.

With 100,000 zeros the total is 5,000,050,000. That is too big for a 32-bit integer, so use `long long` in C++ and `long` in Java.

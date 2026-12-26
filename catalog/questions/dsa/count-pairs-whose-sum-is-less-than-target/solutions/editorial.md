## Check every pair

The pairs that count can be anywhere in the array. So the hard part is counting them without adding up every pair.

The simplest way does add up every pair. Take each position with every position after it. Count the pair when its sum is below the target.

The picture below does this on the first example. The grid has one cell for each pair. Green cells count and blue ones don't. The second-row sum of 5 equals the target, so it is blue.

<figure data-figure="every-pair"></figure>

It is correct, because each pair is added exactly once. But each sum settles only one cell. An array of `n` numbers has `n(n - 1) / 2` pairs, so this takes O(n²) time and O(1) space.

Here `n` is at most 50, so that is at most 1,225 sums. This code is fast enough, and it is a fair answer at these limits. The next one is worth knowing for longer arrays.

## Sort, then sweep from both ends

In a sorted array, one sum below the target proves that others are below it too.

Sorting is safe here. It moves the numbers, but every two of them still form one pair. So the count is the same.

Put `left` on the smallest number and `right` on the largest. The partners of a number are the numbers it can still be paired with. Add the two ends:

- **Below the target:** `right` is the largest partner `left` has. A smaller partner gives a sum no higher, so it fits too. Count all `right - left` partners at once. The number at `left` is done, so move `left` up.
- **Not below the target:** `left` is the smallest partner `right` has. Any other partner gives a sum no lower, so none fits. The number at `right` is done, so move `right` down.

Stop when the two ends meet. One such trip is a sweep, and moving two ends inward like this is called two pointers.

The picture below sweeps the same numbers, now sorted. Watch the grid: one sum colours the rest of a row or a column. Checking every pair took six sums, and here three settle all six pairs.

<figure data-figure="sweep"></figure>

### Why the count is exact

After each step one more number is done, and every pair it still had is settled. A number that is done is never added again. So no pair is missed, and none is counted twice.

### Two ways to miscount

**Adding one per step.** A sum below the target stands for every partner `left` has, not only the one at `right`. The picture below makes this slip on the test `one-step-trap`. It returns 2, but the answer is 5.

<figure data-figure="one-per-sum"></figure>

**Counting a sum equal to the target.** The test `duplicates-trap` has `[2, 3, 2, 3]` with a target of 5. Four of its pairs add up to exactly 5. Only 2 + 2 is below it, so the answer is 1, not 5.

### Cost

Sorting takes O(n log n) time. The sweep adds `n - 1` sums, because one number is done after each sum and the last has no partner. The sort is the larger part, so the total is O(n log n). The sorted copy takes O(n) space.

For 50 numbers the sweep needs 49 sums, not 1,225.

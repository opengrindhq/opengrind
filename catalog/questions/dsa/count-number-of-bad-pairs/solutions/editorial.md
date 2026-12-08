## Check every pair

Take every pair of positions `i < j` and compare the gap in positions, `j - i`, with the gap in values, `nums[j] - nums[i]`. Count the pair when they differ. This is correct. With 100,000 values there are about five billion pairs, so the work is O(n²) time and O(1) space. It is far too slow at the limit.

## Shift each value by its position

Rewrite the condition for a good pair. `j - i = nums[j] - nums[i]` is the same as `nums[j] - j = nums[i] - i`. So a pair is good exactly when two elements share the key `nums[i] - i`.

That turns the problem into counting matches. Walk through the array once. For each element, add the number of earlier elements that had the same key. Keep a hash map of how many times each key has been seen. At the end, subtract the good pairs from the total of n(n − 1) / 2 pairs. Every pair is either good or bad, so the rest are bad.

Walk through `[1, 2, 9, 4]`. The keys `nums[i] - i` are 1, 1, 7, 1.

| Position | Key | Earlier matches | Good so far |
|---|---|---|---|
| 0 | 1 | 0 | 0 |
| 1 | 1 | 1 | 1 |
| 2 | 7 | 0 | 1 |
| 3 | 1 | 2 | 3 |

There are 4 · 3 / 2 = 6 pairs and 3 good ones, so the answer is 3.

The time is O(n) and the space is O(n). The total can reach about five billion, so it needs a 64-bit integer.

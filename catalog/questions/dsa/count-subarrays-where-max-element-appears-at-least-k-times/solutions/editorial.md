## Check every subarray

Find the largest value of the whole array once. Then, for each start, scan to the right and count the copies of that value. Every end where the count has reached k is one subarray that counts.

There are about 5 billion subarrays when the array has 100,000 numbers, so this is O(n²) time and O(1) space. It is correct, but too slow at the limit.

## Track where the largest value sits

Only the copies of the largest value matter, so keep their positions as the walk goes left to right. Take an end `e`. If the k-th newest copy is at position `p`, then every start from 0 up to `p` gives a subarray that ends at `e` and holds at least k copies. So each end adds `p + 1`.

The positions list grows with the copies, so the time is O(n) and the space is O(n). The answer can be past 32 bits, so keep the total in a 64-bit number.

Walk through example 1, `nums = [2, 1, 2, 2]` with k = 2. The largest value is 2.

| End | Value | Positions of 2 so far | 2nd newest copy | Adds | Total |
|---|---|---|---|---|---|
| 0 | 2 | 0 | none yet | 0 | 0 |
| 1 | 1 | 0 | none yet | 0 | 0 |
| 2 | 2 | 0, 2 | 0 | 0 + 1 = 1 | 1 |
| 3 | 2 | 0, 2, 3 | 2 | 2 + 1 = 3 | 4 |

The answer is 4.

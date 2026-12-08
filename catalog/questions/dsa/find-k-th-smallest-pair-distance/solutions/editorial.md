## List every gap and sort them

Compute the gap of every pair of positions, sort all the gaps, and read place k. This is correct, but 10,000 numbers make about 50 million pairs, and the list alone takes far too much memory. Time O(n² log n), space O(n²).

## Binary search the answer, count pairs by a double loop

The answer is some gap, so search for it. Guess a value d and count the pairs whose gap is at most d. If at least k pairs fit, the answer is d or lower; otherwise it is higher. Each count uses two nested loops over all pairs. The search takes about log of the widest gap steps, so the total is O(n² log W), where W is the largest value minus the smallest. This is still too slow at the limits.

## Binary search the answer, count pairs with a sliding window

Sort the values first. Then the pairs under a guess d can be counted in one pass. For each right end r, move a left end l forward until nums[r] − nums[l] ≤ d. Every position from l up to r − 1 forms a pair with r, so add r − l. The left end never moves back, so one pass is linear.

Here is `nums = [8, 1, 5, 12]`, sorted to `[1, 5, 8, 12]`, with k = 3:

| Guess d | Pairs with gap at most d | At least 3? |
|---|---|---|
| 3 | 1 (only 5 and 8) | no, so the answer is higher |
| 4 | 3 (1 and 5, 5 and 8, 8 and 12) | yes |

The smallest guess with at least 3 pairs is 4, which matches the third gap in order. Each guess costs O(n) and there are O(log W) guesses, so the total is O(n log n + n log W), with O(1) space beyond the sort.

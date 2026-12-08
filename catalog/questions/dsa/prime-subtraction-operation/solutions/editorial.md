## Linear scan for largest prime

To make `nums` strictly increasing, each element must be strictly greater than the preceding element: `nums[i] > prev` (with `prev = 0` initially). Furthermore, making `nums[i]` as small as possible leaves the largest possible room for all remaining elements.

For each index `i`, we need `nums[i] - p > prev`, which rearranges to `p < nums[i] - prev`. To minimize the resulting value, we want the largest prime `p` satisfying this condition. If such a prime exists, we subtract it from `nums[i]`. If no such prime exists, we keep `nums[i]` as is. If `nums[i] <= prev`, we cannot satisfy the condition and return `false`.

In this approach, primes up to 1000 are precomputed, and we scan backwards linearly to find the largest valid prime. This takes O(n × M) time and O(M) space, where M = 1000.

## Binary search largest prime

Since the precomputed prime list is sorted, we can replace the linear scan with binary search. Using `bisect_left` on `target = nums[i] - prev`, the prime immediately to the left is the largest prime strictly less than `target`.

Walkthrough on `nums = [7, 12, 10, 14]`:
- Start with `prev = 0`.
- At index 0, `nums[0] = 7`, `target = 7 - 0 = 7`. The largest prime less than 7 is 5. `nums[0]` becomes `7 - 5 = 2`. Update `prev = 2`.
- At index 1, `nums[1] = 12`, `target = 12 - 2 = 10`. The largest prime less than 10 is 7. `nums[1]` becomes `12 - 7 = 5`. Update `prev = 5`.
- At index 2, `nums[2] = 10`, `target = 10 - 5 = 5`. The largest prime less than 5 is 3. `nums[2]` becomes `10 - 3 = 7`. Update `prev = 7`.
- At index 3, `nums[3] = 14`, `target = 14 - 7 = 7`. The largest prime less than 7 is 5. `nums[3]` becomes `14 - 5 = 9`. Update `prev = 9`.

The array becomes `[2, 5, 7, 9]`, which is strictly increasing, so return `true`.

Time complexity is O(n log M + M log log M), and space complexity is O(M) to store the primes.

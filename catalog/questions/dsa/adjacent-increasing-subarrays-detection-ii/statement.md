A subarray is strictly increasing when each number in it is larger than the one before it. A single number counts as strictly increasing.

You are given an array of integers `nums`. Find the largest `k` for which there is a position `a` such that both of these hold:

- The `k` numbers starting at position `a` are strictly increasing.
- The `k` numbers starting at position `a + k` are strictly increasing.

Positions are numbered from 0, and both blocks must fit inside the array. In other words, two blocks of length `k` sit side by side, and both blocks are strictly increasing. Return the largest such `k`.

## Constraints

- `2 <= nums.length <= 2 * 10^5`
- `-10^9 <= nums[i] <= 10^9`

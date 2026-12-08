You are given a list of integers `nums`, and two integers `k` and `limit`. Find a non-empty subsequence of `nums` whose alternating sum is exactly `k`, and whose product is as large as possible without going over `limit`. Return that product. If no subsequence has alternating sum `k` and a product of at most `limit`, return `-1`.

A subsequence keeps the order of `nums` and may skip any numbers. The alternating sum of a subsequence is taken from left to right: its 1st, 3rd, 5th and so on numbers are added, and its 2nd, 4th, 6th and so on numbers are subtracted. The product of a subsequence containing a 0 is 0.

## Constraints

- `1 <= nums.length <= 150`
- `0 <= nums[i] <= 12`
- `-10^5 <= k <= 10^5`
- `1 <= limit <= 5000`

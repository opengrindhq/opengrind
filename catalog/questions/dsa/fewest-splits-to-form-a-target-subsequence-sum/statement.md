You are given a list `nums` where every element is a power of two, and an integer `target`.

In one operation you pick an element `v` in the list that is greater than 1. You remove it and append two copies of `v / 2` to the end of the list.

Return the fewest operations needed so that some subsequence of the list adds up to `target`. A subsequence keeps the original order of the elements it uses, and it may use any set of them. If no number of operations makes this possible, return -1.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 2^30`
- `nums[i]` is a power of two
- `1 <= target < 2^31`

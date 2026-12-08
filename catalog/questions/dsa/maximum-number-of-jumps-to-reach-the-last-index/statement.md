You are given a list `nums` of `n` integers and an integer `target`. The indexes run from `0` to `n - 1`.

A jump goes from index `i` to a later index `j`, so `i < j`. It is allowed only when the two values are at most `target` apart, in either direction: `|nums[j] - nums[i]| <= target`.

You start at index `0`. A route is a chain of allowed jumps that ends at index `n - 1`. Find the largest number of jumps any such route can make.

Return that number, or `-1` when index `n - 1` cannot be reached.

## Constraints

- `2 <= nums.length <= 1000`
- `-10^9 <= nums[i] <= 10^9`
- `0 <= target <= 2 * 10^9`

You are given an array of integers `nums`. Pick some of its elements, keeping their original order, to form a list `sub`.

Call `sub` good when all of its neighbouring pairs have sums of the same parity. That means the sum of `sub[0]` and `sub[1]`, the sum of `sub[1]` and `sub[2]`, and so on, all leave the same remainder when divided by 2. A list with only two numbers is always good, because it has one pair.

Find the largest number of elements that a good list taken from `nums` can have.

## Constraints

- `2 <= nums.length <= 2 * 10^5`
- `1 <= nums[i] <= 10^7`

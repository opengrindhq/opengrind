You are given an array `nums`. Cut it into two parts that sit side by side: a left part made of the first few values, and a right part made of all the rest. Both parts must be non-empty.

A cut is good when every value in the left part is less than or equal to every value in the right part.

Return the length of the left part for a good cut that uses the fewest values on the left. Every test has at least one good cut.

## Constraints

- `2 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^6`
- At least one good cut exists for the given `nums`.

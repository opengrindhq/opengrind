A family tree has `n` people, numbered 0 to n - 1, with person 0 at the top. `parents[i]` is the parent of person `i`, and `parents[0]` is -1.

Every person carries one gene value, given as `nums[i]`. All gene values are different integers.

The family of a person is that person together with all of their descendants. For each person, find the smallest positive whole number that no one in their family carries.

Return a list whose entry `i` is that number for person `i`.

## Constraints

- `2 <= n <= 10^5`, where `n` is `parents.length` and also `nums.length`
- `parents[0] == -1`, and `0 <= parents[i] <= n - 1` for every other `i`
- `parents` describes a valid tree rooted at person 0
- `1 <= nums[i] <= 10^5`
- Every value in `nums` is different

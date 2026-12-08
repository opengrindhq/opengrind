You get a list of whole numbers `nums` and a count `k`. Build a new list of exactly `k` numbers by picking values from `nums`, keeping their original order.

Compare two lists of the same length from the left. The list that holds the smaller number at the first place they differ is the more competitive one. Return the most competitive list you can build.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `1 <= k <= nums.length`

Look at the prefixes of a list of positive integers. A prefix is the first `k` numbers of the list, for every `k` from 1 up to the full length.

A prefix is good when you can delete exactly one number from it so that every value still in the prefix appears the same number of times. Deleting the only number of a one-number prefix leaves nothing, and that also counts as good.

Return the length of the longest good prefix.

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`

You get a list of positive integers, `nums`. Values may repeat. A prefix is the first `k` numbers of the list, for any `k` from 1 up to the full length.

A prefix is good when you can delete exactly one number from it so that every value still in the prefix appears the same number of times. Deleting the only number of a one-number prefix leaves nothing, and that also counts as good.

<figure data-figure="question"></figure>

Return the length of the longest good prefix.

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`

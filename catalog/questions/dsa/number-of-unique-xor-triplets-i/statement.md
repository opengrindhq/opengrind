You have a list `nums` that holds every integer from 1 to `n` exactly once, in some order. `n` is the length of the list.

Pick three positions `i`, `j` and `k` with `i <= j <= k`. The same position may be picked two or three times. Then take the bitwise XOR (exclusive or) of the three values: `nums[i] XOR nums[j] XOR nums[k]`.

<figure data-figure="question"></figure>

Return how many different results you can get over all such picks.

## Constraints

- `1 <= nums.length <= 10^5`
- `nums` is a permutation of the integers from 1 to `nums.length`

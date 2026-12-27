Integers arrive one at a time. You get them in arrival order as `nums`, and a number `k`. After each one arrives, report the `k` values that have appeared most often so far.

Rank the values by how many times each has appeared so far, most first. Ties go to the smaller value. If fewer than `k` different values have appeared, report them all.

Return a list with one report for each arrival. Report `i`, counting from 0, is the ranked list after the first `i + 1` integers have arrived.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 100000`
- `-10^9 <= nums[i] <= 10^9`
- `1 <= k <= 10`

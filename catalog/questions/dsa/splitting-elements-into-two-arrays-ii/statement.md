You are given a list `nums` of `n` integers. Build two lists, `arr1` and `arr2`, by placing the elements of `nums` one at a time, in their order in `nums`.

The first element goes into `arr1` and the second element goes into `arr2`. Each element after those is placed by comparing two counts. For an element `x`, let `big1` be the number of values in `arr1` that are strictly greater than `x`, and let `big2` be the same count for `arr2`. Counts are taken before `x` is placed.

- If `big1` is greater than `big2`, `x` goes into `arr1`.
- If `big2` is greater than `big1`, `x` goes into `arr2`.
- If the two counts are equal, `x` goes into the list with fewer elements.
- If the counts are equal and the lists are the same length, `x` goes into `arr1`.

Return `arr1` followed by `arr2`, joined into one list. The picture shows one value about to be placed.

<figure data-figure="question"></figure>

## Constraints

- `3 <= n <= 10^5`
- `1 <= nums[i] <= 10^9`. Values may repeat.

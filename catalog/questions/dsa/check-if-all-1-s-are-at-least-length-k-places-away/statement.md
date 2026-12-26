You are given a binary array `nums`, where every entry is `0` or `1`, and an integer `k`.

Two 1s are neighbours when no other 1 lies between them.

Return `true` if every pair of neighbouring 1s has at least `k` zeros between them, and `false` otherwise. An array with fewer than two 1s has no pair to check, so return `true`. The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= k <= nums.length`
- `nums[i]` is `0` or `1`

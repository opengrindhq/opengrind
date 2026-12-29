You are given an array of positive integers `nums`, in any order. Find every triplet of values `a`, `b`, `c` from the array with `a < b < c` and `a² + b² = c²`.

<figure data-figure="question"></figure>

A value may appear several times in the array. Each triplet of values is still listed only once.

Write each triplet as `[a, b, c]`. Return the triplets sorted by `c`, and those with the same `c` sorted by `a`. If there are none, return an empty list.

## Constraints

- `1 <= nums.length <= 2000`
- `1 <= nums[i] <= 10000`

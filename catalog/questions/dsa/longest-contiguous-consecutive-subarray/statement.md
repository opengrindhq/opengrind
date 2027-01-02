You are given an array `arr` of `N` distinct integers. A stretch of neighbouring elements counts when its values, put in order, are consecutive integers with none missing. The values may appear in any order inside the stretch.

For example, `5, 7, 6` counts, because it holds 5, 6 and 7. But `6, 8, 10` doesn't, because 7 and 9 are missing. A single element always counts.

Return the length of the longest stretch that counts.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N <= 5000`
- `1 <= arr[i] <= 10^9`
- All elements are distinct.

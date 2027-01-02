You are given an array `values` of integers. Its length is always odd.

Repeat this step until one value is left:

1. Pick any value except the first and the last one.
2. Remove it, and merge its two neighbors into one value: their sum.

The removed value is gone for good, and each step leaves the array two values shorter.

Return the largest value you can end with.

<figure data-figure="question"></figure>

## Constraints

- `3 <= values.length <= 99999`
- The length of `values` is odd
- `-10000 <= values[i] <= 10000`

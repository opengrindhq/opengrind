You are given an array `arr` of `n` integers. Indices start at 0, and values can be negative.

Each index `i` has a special sum, made of two parts:

- the first part is the sum of the elements from index 0 through `i`
- the second part is the sum of the elements from index `i` through the end

Element `i` is in both parts, so it is counted twice.

<figure data-figure="question"></figure>

Return the smallest special sum over all indices.

## Constraints

- `1 <= n <= 5000`
- `-500 <= arr[i] <= 499`

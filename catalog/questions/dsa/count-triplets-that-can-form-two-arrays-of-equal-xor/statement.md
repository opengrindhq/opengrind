You are given an array of integers `arr`. Count the triples of indices `(i, j, k)`, with `0 <= i < j <= k < arr.length`, whose two parts have the same XOR:

- the first part is `arr[i]` to `arr[j - 1]`
- the second part is `arr[j]` to `arr[k]`

The XOR of a part is the bitwise XOR of all its values. Each part has at least one value, and when `j` equals `k` the second part is a single value. Values may repeat.

Return the number of such triples, or 0 if there are none.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 300`
- `1 <= arr[i] <= 10^8`

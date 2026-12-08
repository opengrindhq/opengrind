You have two lists of integers, `arr` and `brr`, of the same length `n`. You may change `arr` in either of these ways, as many times as you like:

- Cut `arr` into contiguous pieces and rearrange the pieces in any order. Each such rearrangement costs `k`. A single cut may give pieces of any size, including single elements.
- Pick one element and add or subtract a positive whole number `x` to it. This costs `x`.

Return the least total cost that makes `arr` equal to `brr`, position by position.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `arr` and `brr`
- `0 <= k <= 2 * 10^10`
- `-10^5 <= arr[i] <= 10^5`
- `-10^5 <= brr[i] <= 10^5`

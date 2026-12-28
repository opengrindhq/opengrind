You get two integer arrays, `arr1` and `arr2`, of the same length `n`. Each number of `arr1` is paired with each number of `arr2`, so there are `n * n` pairs.

The XOR of two numbers compares them in binary, digit by digit. The result has a 1 in each place where the two digits differ, and a 0 where they are the same.

Find `arr1[i] XOR arr2[j]` for every pair of indices `i` and `j`, and add up all the results. Return the sum modulo `1000000007`, which is its remainder after dividing by that number.

Values can repeat. Every pair of indices counts, even when its numbers match another pair's.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr1.length == arr2.length <= 10^5`
- `0 <= arr1[i] <= 10^9`
- `0 <= arr2[j] <= 10^9`

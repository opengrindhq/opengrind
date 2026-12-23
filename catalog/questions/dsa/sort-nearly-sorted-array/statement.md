You are given an array `arr` of `n` integers and an integer `k`. The array is nearly sorted: every value is at most `k` positions away from its place in the sorted array. The input always follows this rule.

Return the values of `arr` in sorted order, smallest first. Values can repeat, and every copy stays in the output.

<figure data-figure="question"></figure>

Here the 20 is at position 3 and belongs at position 1, which is 2 places away.

Aim for O(n log k) time. The tests check only the returned array.

## Constraints

- `2 <= n <= 5000`, where `n` is the length of `arr`
- `1 <= k < n`
- `1 <= arr[i] <= 10^9`

You are given an array `arr` of `n` integers and an integer `k`. Every value in `arr` is at most `k` positions away from the place it would occupy in the sorted array. The input always follows this rule.

Return the values of `arr` in sorted order, smallest first.

Aim for O(n log k) time. The tests check only the returned array, not the running time.

## Constraints

- `2 <= n <= 5000`, where `n` is the length of `arr`
- `1 <= k < n`
- `1 <= arr[i] <= 10^9`

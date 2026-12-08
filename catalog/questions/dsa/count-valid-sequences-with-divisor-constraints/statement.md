Positions are numbered 1 to N from the left. You are given `arr` of length N. Each entry is either -1, meaning unknown, or a fixed value.

Replace every -1 with a non-negative integer. A complete sequence is nice when both rules hold:
- For every position k, `0 <= arr[k] <= k`. The second rule with k = m also forces `arr[k] < k`, so a value equal to its own position is never allowed.
- For every pair of positions k and m where k divides m (k may equal m), `arr[k] = arr[m] mod k`.

Return the number of ways to replace the -1 entries so that the sequence is nice, modulo `10^9 + 7`. The fixed entries never change, so if they already break a rule, the answer is 0.

## Constraints

- `1 <= N <= 3000`
- Each element is -1 or an integer from `0` to `10^6`.

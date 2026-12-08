You get a list `original` of length `n`, and a list `bounds` of `n` pairs. Pair `i` is `[low_i, high_i]`.

A copy is a new list `copy` of length `n` that follows two rules:

- It keeps every step of the original. For each `i` from 1 to `n - 1`, `copy[i] - copy[i - 1]` equals `original[i] - original[i - 1]`.
- Each entry sits inside its own pair. For each `i` from 0 to `n - 1`, `low_i <= copy[i] <= high_i`.

Return how many copies there are. Copies are different when any entry differs.

## Constraints

- `2 <= n <= 10^5`, where `n` is the length of `original`
- `bounds` has the same length, and each pair has two entries
- `1 <= original[i] <= 10^9`
- `1 <= low_i <= high_i <= 10^9`

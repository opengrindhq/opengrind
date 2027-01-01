You have two lists of integers, `first` and `second`, each of the same even length `n`. Values may repeat, and a value may be in both lists.

Remove exactly `n / 2` entries from `first` and exactly `n / 2` entries from `second`. Then put everything that is left into one set, which keeps a single copy of each value.

<figure data-figure="question"></figure>

Return the largest size that set can have.

## Constraints

- `2 <= n <= 2 * 10^4`
- `n` is even.
- `1 <= first[i], second[i] <= 10^9`

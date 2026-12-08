Given an integer `n`, build a triangle of letters with `n` rows. Row `k`, counting from 0, uses the first `n - k` uppercase letters of the alphabet, starting at `A`. Write those letters from left to right, then write them again in reverse order to the right, so each row reads the same both ways.

The first row is the widest. Each row after it is two characters shorter than the one before, so the last row is just two letters.

Return the `n` rows as a list of strings, from the first (widest) row to the last.

## Constraints

- `1 <= n <= 26`

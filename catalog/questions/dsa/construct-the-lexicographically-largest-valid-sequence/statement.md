Build a sequence of 2n - 1 numbers, where every number is between 1 and n, and these rules hold:

- The number 1 appears exactly once.
- Each number from 2 to n appears exactly twice.
- For each number k from 2 to n, its two copies sit exactly k positions apart. Positions are counted from 0, so the copies sit at positions p and p + k.

Return the lexicographically largest sequence that follows these rules. One sequence is larger than another when, at the first position where they differ, it has the bigger number. A valid sequence always exists for every n in the range below.

## Constraints

- `1 <= n <= 20`

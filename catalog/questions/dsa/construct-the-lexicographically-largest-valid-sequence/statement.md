Build a sequence of 2n - 1 numbers, using the numbers from 1 to n, so that these rules hold:

- The number 1 appears exactly once.
- Each number from 2 to n appears exactly twice.
- For each number k from 2 to n, its two copies sit exactly k positions apart. Positions are counted from 0, so the copies sit at positions p and p + k.

Return the lexicographically largest sequence that follows these rules. One sequence is larger than another when it has the bigger number at the first position where they differ. A valid sequence exists for every n in the range below.

The picture shows the answer for n = 4, and another sequence that follows the rules but is smaller.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 20`

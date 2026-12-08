Build a sequence of digit strings, starting with `"1"`. Every other term is derived from the one just before it. Scan the previous term from left to right and group neighbouring equal digits together. For each group, write its size and then its digit, and place these pairs one after another to form the next term.

Here `"1112233"` contains a group of three 1s, a group of two 2s and a group of two 3s, so the term after it is `"312223"`.

Take a whole number `n` from 1 up. Output the term found at position `n`, where position 1 holds the first term.

## Constraints

- `1 <= n <= 30`

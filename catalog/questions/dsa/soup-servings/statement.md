Two soups, A and B, each start with `n` ml. Each turn, one of four servings is picked at random, each with chance one quarter:

- 100 ml of A and no B,
- 75 ml of A and 25 ml of B,
- 50 ml of A and 50 ml of B,
- 25 ml of A and 75 ml of B.

If a serving needs more of a soup than is left, the serving takes whatever remains of that soup. The process ends as soon as either soup is empty. If `n` is 0, both soups are empty from the start, which counts as both becoming empty at the same time.

Return the chance that soup A is empty first, plus half the chance that both soups become empty at the same time. An answer within 10^-5 of the true value is accepted.

## Constraints

- `0 <= n <= 10^9`

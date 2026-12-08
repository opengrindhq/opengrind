## Memoize every amount with no cut-off

Count each soup in units of 25 ml, rounding up, so a volume of 75 ml is 3 units. Let `prob(a, b)` be the answer when A has `a` units and B has `b`. Each turn is one of four servings, so the answer is the average of four next states, each reduced by its serving:

- `prob(a, b) = 0.25 * (prob(a-4, b) + prob(a-3, b-1) + prob(a-2, b-2) + prob(a-1, b-3))`

When a soup is empty the process ends. If A is empty and B is not, the answer is 1. If B is empty and A is not, it is 0. If both are empty together, it is 0.5.

Remembering every pair `(a, b)` that comes up is correct. But the table has about `units²` entries, which is far too many for a volume near 10^9.

## Stop once the answer is close enough to 1

On average a turn serves 62.5 ml of A and only 37.5 ml of B, so the chance that A empties first rises toward 1 as the volume grows. At 4,000 ml it is about 0.99997, which is more than 10^-5 below 1. At 4,799 ml it is about 0.999995, which is within 10^-5. So any volume of 4,800 ml or more can safely return 1.0 directly.

Below that, the volume is at most 192 units, so the memoised table has at most 193 by 193 entries. The work is bounded by a constant, so the time and space are O(1).

Take `n = 75`, which is 3 units. The answer is `prob(3, 3)`:

- `prob(3, 3) = 0.25 * (prob(-1, 3) + prob(0, 2) + prob(1, 1) + prob(2, 0))`
- `prob(-1, 3) = 1` and `prob(0, 2) = 1`, because A is empty and B is not.
- `prob(2, 0) = 0`, because B is empty and A is not.
- `prob(1, 1) = 0.25 * (1 + 0.5 + 0.5 + 0.5) = 0.625`, using 0.5 for each serving that empties both soups together.

So `prob(3, 3) = 0.25 * (1 + 1 + 0.625 + 0) = 0.65625`.

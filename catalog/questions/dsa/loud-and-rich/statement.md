There are `n` people, numbered from 0 to `n - 1`. No two have the same amount of money, and no two are equally quiet.

Each pair `[a, b]` in `richer` means person `a` has more money than person `b`. The pairs carry through: if `a` is richer than `b`, and `b` is richer than `c`, then `a` is richer than `c`. The pairs never contradict each other.

`quiet[x]` is the quietness level of person `x`. A lower level means a quieter person.

The group of person `x` is `x` together with everyone the pairs show to be richer than `x`, through any number of links. If the pairs don't say who is richer, neither person is in the other's group.

Return a list `answer` of length `n`, where `answer[x]` is the number of the quietest person in the group of `x`.

<figure data-figure="question"></figure>

## Constraints

- `n == quiet.length`
- `1 <= n <= 500`
- `quiet` holds each whole number from 0 to `n - 1` exactly once.
- `0 <= richer.length <= n * (n - 1) / 2`
- Each pair `[a, b]` has `0 <= a, b < n` and `a != b`.
- No pair appears twice in `richer`.
- No chain of pairs leads back to the person it started from.

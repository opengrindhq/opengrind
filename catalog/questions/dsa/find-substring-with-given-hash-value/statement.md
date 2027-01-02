Each letter has a value: `a` is 1, `b` is 2, and so on up to `z`, which is 26.

The hash of a string of `k` letters is worked out from a base `power` and a number `modulo`:

1. Multiply the first letter's value by 1, the second by `power`, the third by `power^2`, and so on. The last letter's value is multiplied by `power^(k-1)`.
2. Add the results.
3. Take the remainder after dividing by `modulo`.

Given a string `s` and the integers `power`, `modulo`, `k` and `hash_value`, return the substring of `s` with exactly `k` letters whose hash is `hash_value`. If there are several, return the one that starts earliest. There is always at least one.

A substring is a run of neighbouring letters of `s`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= k <= s.length <= 2 * 10^4`
- `1 <= power, modulo <= 10^9`
- `0 <= hash_value < modulo`
- `s` contains only lowercase English letters.

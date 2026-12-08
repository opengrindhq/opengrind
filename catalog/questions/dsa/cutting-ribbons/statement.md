You are given a list `ribbons`, where `ribbons[i]` is the length of the `i`th ribbon, and a whole number `k`.

You may cut any ribbon into pieces of whole-number lengths, or leave it uncut. Any leftover that is not used can be thrown away.

Find the longest length `x` for which you can cut out at least `k` pieces that are each exactly `x` long. Return `x`. If no length works, return `0`.

## Constraints

- `1 <= ribbons.length <= 10^5`
- `1 <= ribbons[i] <= 10^5`
- `1 <= k <= 10^9`

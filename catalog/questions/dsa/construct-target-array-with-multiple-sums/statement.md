Given an array `target` of `n` positive integers, imagine a second array that starts with `n` ones. You may repeat this move as often as you like:

- Find the sum `x` of all the values in the second array right now.
- Pick any position `i` and set the value at that position to `x`.

Return `true` if the second array can end up exactly equal to `target`, and `false` otherwise.

## Constraints

- `1 <= n <= 5 * 10^4`
- `1 <= target[i] <= 10^9`

A die has `k` faces, numbered from 1 to `k`. It was rolled `n` times, and the result of roll `i` is `rolls[i]`. You are given the array `rolls` and the number `k`.

A sequence of length L is a list of L faces, each from 1 to `k`. A sequence can be taken from `rolls` if its faces appear in `rolls` in the same order, with other rolls allowed in between. The rolls do not need to be next to each other.

Return the length of the shortest sequence that cannot be taken from `rolls`.

## Constraints

- `1 <= rolls.length <= 10^5`
- `1 <= k <= 10^5`
- `1 <= rolls[i] <= k`

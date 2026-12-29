You are given T separate cases. Case `i` has two integers, `n_values[i]` (called N) and `m_values[i]` (called M).

For one case, an array of N whole numbers is picked at random. Each number is from 0 to M - 1, and numbers can repeat. All M^N arrays are equally likely. Find the chance that the array is sorted in non-decreasing order, meaning each value is at least the one before it.

<figure data-figure="question"></figure>

The chance is a fraction p / q in lowest terms. Return it as a whole number: the one x with `0 <= x < 10^9 + 7` for which x × q and p leave the same remainder when divided by `10^9 + 7`. For 3 / 4, x is 750000006, because 750000006 × 4 = 3000000024, which leaves 3.

Return one answer per case, in the same order.

## Constraints

- `1 <= T <= 10`, where `T` is the length of `n_values`
- `2 <= N <= 1000` for every case
- `2 <= M <= 1000` for every case
- `n_values` and `m_values` have the same length T

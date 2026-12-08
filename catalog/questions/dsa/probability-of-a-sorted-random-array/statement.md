You are given T separate cases. Case i has two integers, n_values[i] (called N) and m_values[i] (called M).

For one case, choose N whole numbers, each from 0 up to M - 1, uniformly at random. Every one of the M^N arrays is equally likely. The task is the chance that the array comes out sorted in non-decreasing order, meaning each value is at least the one before it.

Write the chance as a fraction p / q in lowest terms. Return the integer x with 0 <= x < 10^9 + 7 such that x times q leaves the same remainder as p when divided by 10^9 + 7. Return one answer per case, in the same order.

## Constraints

- `1 <= T <= 10`, where `T` is the length of `n_values`
- `2 <= N <= 1000` for every case
- `2 <= M <= 1000` for every case
- `n_values` and `m_values` have the same length T

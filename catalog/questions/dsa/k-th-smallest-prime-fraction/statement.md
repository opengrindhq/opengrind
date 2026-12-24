You are given a list `arr` and a whole number `k`. The list starts with `1`, and every later value is a prime number. The values are strictly increasing, so none repeats.

Take any two values from the list. Put the earlier one on top and the later one underneath, and you have a fraction. Every pair makes one fraction, and no two of these fractions are equal.

<figure data-figure="question"></figure>

Line the fractions up from smallest to largest, counting places from 1. Return the fraction in place `k` as `[numerator, denominator]`.

## Constraints

- `2 <= arr.length <= 1000`
- `1 <= arr[i] <= 3 * 10^4`
- `arr[0] == 1`
- `arr[i]` is a prime number for every `i > 0`
- The values in `arr` are strictly increasing.
- `1 <= k <= arr.length * (arr.length - 1) / 2`

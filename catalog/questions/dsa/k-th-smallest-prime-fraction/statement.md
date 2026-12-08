Your input is a strictly increasing list of distinct integers, `arr`. Its first entry is `1` and every later entry is prime. Alongside it you get a whole number `k`.

Take every pair of entries where the first entry sits at an earlier position than the second. Each pair gives a fraction: the earlier value on top, the later value underneath. No two of these fractions are equal. Put them all in ascending order of value.

Return the fraction that sits in slot `k` of that order, as `[numerator, denominator]`.

## Constraints

- `2 <= arr.length <= 1000`
- `1 <= arr[i] <= 3 * 10^4`
- `arr[0] == 1`
- `arr[i]` is a prime number for every `i > 0`
- The values in `arr` are distinct and strictly increasing.
- `1 <= k <= arr.length * (arr.length - 1) / 2`

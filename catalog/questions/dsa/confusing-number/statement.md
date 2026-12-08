Turn a number upside down and read what it says. Some digits still read as digits when turned, and some do not.

Turned digits:

- `0`, `1` and `8` read as themselves.
- `6` reads as `9`, and `9` reads as `6`.
- `2`, `3`, `4`, `5` and `7` don't read as digits at all.

Turning a whole number reverses the order of its digits, and each digit is turned as described above. Any leading zeros in the result are dropped.

A number is confusing when it can be turned into a different number and every one of its digits can be turned. Given `n`, return `true` if it is confusing, and `false` otherwise.

## Constraints

- `0 <= n < 10^9`

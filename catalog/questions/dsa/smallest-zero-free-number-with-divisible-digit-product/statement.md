Two inputs arrive: a string `num` spelling a positive integer without leading zeros, and an integer `t`.

A number is zero-free when none of its digits is `0`. The digit product of a number is the product of all of its digits.

Give back, as a string, the least zero-free integer that is no smaller than `num` and has a digit product that `t` divides evenly. When nothing fits, the answer is `"-1"`.

## Constraints

- `2 <= num.length <= 2 * 10^5`
- `num` contains only the digits `0` to `9`
- `1 <= t <= 10^14`

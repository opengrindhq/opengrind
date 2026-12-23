You are given a number as a string of digits, `num`, and an integer `k`. Remove exactly `k` digits so that the number left is as small as possible. The digits you keep stay in their original order.

<figure data-figure="question"></figure>

Return the smallest number as a string, without leading zeros. If no digit is left, or only zeros are left, return `"0"`.

## Constraints

- 1 <= k <= num.length <= 10^5
- `num` holds only the digits 0 to 9.
- `num` has no leading zeros, except when it is `"0"` itself.

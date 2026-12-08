You get a string `num` of decimal digits, which stands for a very large whole number, and a list `change` of ten digits. Digit `d` maps to the digit `change[d]`.

You may pick one substring of `num`, which is a run of neighbouring characters, and replace every digit in it with the digit it maps to. You may also choose to change nothing.

Return the largest number you can make, as a string. Every choice keeps the same number of digits, so a bigger number is one that is larger at the first position where the two results differ.

## Constraints

- `1 <= num.length <= 10^5`
- `num` consists only of the digits `0` to `9`.
- `change.length == 10`
- `0 <= change[d] <= 9`

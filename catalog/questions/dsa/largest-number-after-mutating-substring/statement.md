You get a string `num` of decimal digits, which stands for a very large whole number. It may begin with zeros. You also get a table, the list `change` of ten digits: digit `d` maps to the digit `change[d]`.

<figure data-figure="question"></figure>

You may pick one substring of `num`, which is a run of neighbouring digits, and replace every digit in it with the digit it maps to. You may also change nothing.

Return the largest number you can make, as a string, keeping any zeros at the front. Every choice keeps the same number of digits, so a bigger number is one that is larger at the first position where the two results differ.

## Constraints

- `1 <= num.length <= 10^5`
- `num` consists only of the digits `0` to `9`.
- `change.length == 10`
- `0 <= change[d] <= 9`

You have a string `num` of decimal digits and a target number. Between each pair of neighbouring digits you may put a `+`, a `-`, a `*`, or nothing at all. Putting nothing joins the two digits into one longer number. Multiplication is done before addition and subtraction, as in ordinary arithmetic.

Return every expression you can build this way whose value equals `target`. Write each expression as a string with no spaces, and return them in any order.

A number inside an expression must not start with `0` unless the number is just `0`. A string of one digit gives one expression: the digit itself.

## Constraints

- `1 <= num.length <= 10`
- `num` contains only the digits `0` to `9`
- `-2^31 <= target <= 2^31 - 1`

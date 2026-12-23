You are given a string of digits, `num`, and an integer `target`. Between each two neighbouring digits, put a `+`, a `-`, a `*`, or nothing. Putting nothing joins the digits into one longer number.

Return every expression made this way whose value is `target`. Work each one out as in ordinary arithmetic, with multiplication before addition and subtraction.

<figure data-figure="question"></figure>

- Use every digit, in the order given.
- A number may not start with `0`, unless it is just `0`. So `1*05` is not allowed, but `1*0+5` is.
- Write each expression with no spaces. Return them in any order, or an empty list if there are none.

## Constraints

- `1 <= num.length <= 10`
- `num` contains only the digits `0` to `9`
- `-2^31 <= target <= 2^31 - 1`

You are given a valid boolean expression as a string made of `1`, `0`, `&` (and), `|` (or), `(` and `)`.

What is in brackets is worked out first. The rest goes from left to right, because `&` and `|` have the same priority: `1|1&0` is `(1|1)&0`, which is 0.

One change does one of two things:

- It turns a digit into the other digit: `1` into `0`, or `0` into `1`.
- It turns an operator into the other operator: `&` into `|`, or `|` into `&`.

Brackets can't be changed.

Return the fewest changes that make the whole expression evaluate to the opposite of its current value.

The picture below shows the first example. It evaluates to 1 now, so the task is to make it 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= expression.length <= 10^5`
- `expression` contains only `1`, `0`, `&`, `|`, `(` and `)`
- `expression` is valid: brackets are matched and never empty, and there is one operator between neighbouring parts

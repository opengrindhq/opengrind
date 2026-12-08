## Evaluate every expression in full

Between each pair of neighbouring digits there are four choices: plus, minus, times, or nothing, which joins the digits into a longer number. So a string of length `n` has `4^(n-1)` expressions. For each one, build the string, skip it if any number has a leading zero, evaluate it with ordinary arithmetic, and keep it if the value is the target.

This is correct. Each expression is built and evaluated in full, so it does more work than needed for each one. It is the reference to check the faster method against.

## Build left to right, track the last term

Build the expression one number at a time, and carry two values: `value`, the total of the expression so far, and `last`, the last term. A term is a number together with the sign or product it belongs to.

For the next number, there are three choices.

- **Plus:** `value + number`. The number starts a new term, so `last` becomes `number`.
- **Minus:** `value - number`. The new term is `-number`.
- **Times:** the last term is multiplied, so it is removed from the total and the product is added back: `value - last + last * number`. The new last term is `last * number`.

Nothing is evaluated twice. A number with a leading zero is never started, so `05` is not tried, but `0` on its own is.

On the second example, `num = "234"`, `target = 14`:

| Expression so far | Total | Last term | Next choice | New total |
|---|---|---|---|---|
| 2 | 2 | 2 | + 3 | 5, last term 3 |
| 2+3 | 5 | 3 | + 4 | 9, dropped at the end |
| 2+3 | 5 | 3 | * 4 | 5 - 3 + 3 × 4 = 14, last term 12 |

The last row ends at the target, so `2+3*4` is returned.

The number of expressions is `4^(n-1)`, and each one costs up to O(n) to build, so the time is O(n · 4^(n-1)) in the worst case. The recursion needs O(n) space.

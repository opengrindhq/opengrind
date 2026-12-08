## Stack of terms

Read the expression once. Keep a stack of finished terms. A plus pushes the number. A minus pushes the negated number. A times pops the last term and pushes it multiplied by the number. A divide does the same with the quotient, truncated toward zero. At the end, the answer is the sum of the stack.

This is O(n) time, because each character is read once. It is O(n) space, because the stack can hold a term for every number in the expression. That space is not needed, as the next approach shows.

## One pass with a total and one open term

Only the most recent term can be changed by a times or divide. So there is no need to keep the others. Keep two values:

- `total`, the sum of all the finished terms.
- `term`, the open term, with its sign.

When a plus or minus arrives, the open term is finished. Add it to `total`, then start a new open term with the number and the sign. When a times or divide arrives, change the open term in place.

Take `100 - 7 * 3 + 40 / 9`. Each row shows the state after the operator before a number is applied.

| Number | Operator before it | total | open term |
|---|---|---|---|
| 100 | start | 0 | 100 |
| 7 | - | 100 | -7 |
| 3 | * | 100 | -21 |
| 40 | + | 79 | 40 |
| 9 | / | 79 | 4 |

At the end, the answer is `total + term`, which is 79 + 4 = 83.

This is O(n) time and O(1) space. Each character is read once, and only two numbers are kept.

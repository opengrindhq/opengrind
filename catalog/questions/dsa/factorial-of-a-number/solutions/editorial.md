## Multiply down from n

The answer for `n` is `n` times the answer for one less, and the answer for 0 is 1. So a function can call itself with one less each time until it reaches 0, then multiply the results back up on the way out. Each call does one multiplication, so the time is O(n). The calls wait on the call stack, one per number, so the space is also O(n).

## Multiply up from 1

Start with a product of 1. Then, for each whole number from 2 up to `n`, multiply the product by that number. For 0 the loop never runs and the answer stays 1, which is the value the statement asks for.

On `n` = 5:

| Step | Number multiplied | Product |
|---|---|---|
| Start | none | 1 |
| 1 | 2 | 2 |
| 2 | 3 | 6 |
| 3 | 4 | 24 |
| 4 | 5 | 120 |

The answer is 120. The loop does `n - 1` multiplications, so the time is O(n). It keeps one product and one loop counter, so the space is O(1).

The loop is the one to write. It does the same work as the recursion without the call stack.

## Multiply position by position

Each position of the string is chosen on its own. An even position has five choices (0, 2, 4, 6, 8). An odd position has four (2, 3, 5, 7). Because the positions do not affect each other, the total is the product of the choices.

Walk through the loop for `n = 3`. Start at 1 and multiply by the choices for each position in turn.

| Position | Kind | Multiply by | Running product |
|---|---|---|---|
| 0 | even | 5 | 5 |
| 1 | odd | 4 | 20 |
| 2 | even | 5 | 100 |

The answer is 100. This loop does one step per position, so the time is O(n) and the space is O(1). It is correct, but `n` can be as large as 10¹⁵, so it is far too slow at the top of the range.

## Fast powers of each part

The string of length `n` has `(n + 1) / 2` even positions and `n / 2` odd positions (both rounded down). The answer is 5 raised to the first count, times 4 raised to the second, modulo 1000000007.

Raising a number to a large power takes only about 50 squarings if you square as you go and multiply in the bits of the exponent. Each partial product is reduced modulo 1000000007 at every step, so it stays small.

For `n = 3` there are two even positions and one odd position: 5² × 4 = 100.

The time is O(log n) and the space is O(1).

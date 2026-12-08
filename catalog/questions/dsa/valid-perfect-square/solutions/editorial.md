## Try every number up to num

Any root of `num` is a whole number between 1 and `num`, so the simplest check is to multiply each of them by itself. It is correct, but for a number near two billion it runs billions of times: O(n) time, O(1) space.

## Count up the roots

A root above the square root of `num` squares to something too big, so there is no need to go further. Multiply 1, 2, 3 and so on, and stop once the square passes `num`. The largest root needed is about 46,341, so this is fast in practice: O(√n) time, O(1) space.

## Narrow the range of roots

Keep a low and a high bound for the root, starting at 1 and `num`. Test the middle root. If its square is too small, the root is higher, so move the low bound up. If it is too big, move the high bound down. Each test throws away half of the candidates, so about 31 tests cover every root up to two billion: O(log n) time, O(1) space.

Multiplying the middle root by itself can pass the 32-bit limit near the top of the range, so use a 64-bit type for the square in C++ and Java. The sum `low + high` can overflow a 32-bit integer too, so keep both bounds in the 64-bit type.

Walking through `num = 49`:

| Low | High | Middle | Middle squared | Move |
|---|---|---|---|---|
| 1 | 49 | 25 | 625 | high = 24 |
| 1 | 24 | 12 | 144 | high = 11 |
| 1 | 11 | 6 | 36 | low = 7 |
| 7 | 11 | 9 | 81 | high = 8 |
| 7 | 8 | 7 | 49 | found |

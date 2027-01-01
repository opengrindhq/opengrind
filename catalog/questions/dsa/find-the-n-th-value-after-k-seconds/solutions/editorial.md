## Simulate every second

Each cell needs the sum of everything to its left. Adding that up afresh for every cell repeats the same additions: about `n²/2` of them each second. With `n` and `k` at 1,000, that is half a billion.

Go left to right and keep a running total instead. When we reach a cell, the old values before it are already added up. Add the cell's own old value, and that total is its new value.

The picture below runs `n = 3`, `k = 3`, one cell at a time. Watch where each number comes from: the cell on its left plus the cell above it.

<figure data-figure="seconds"></figure>

All cells change at the same time, so each sum must use old values. The running total does: it takes in a cell's old value just before that cell is replaced. Summing the row again after replacing cells is the trap. For `n = 3`, `k = 2` it gives 8 instead of 6.

Take the remainder after every addition, so the numbers stay small. Each second is one pass over `n` cells, so the time is O(n × k): at most 1,000,000 additions here, which is fast enough. The cells take O(n) space.

A row of running totals like this is called prefix sums. In an interview this is a good first answer. The next part shows how to skip most of the cells.

## Binomial coefficient with modular inverses

We work out `n` cells every second, but we return only one. To reach it directly, we need to know what its value counts.

Every value past the first column is the cell above plus the cell on its left. That is also how you count routes through a grid, moving right or down. So the last value is the number of routes from the top-left corner to the last cell.

<figure data-figure="routes"></figure>

Every route has `k` moves down and `n - 1` moves right. Only their order differs. The number of orders is the number of ways to choose which `k` of the `n - 1 + k` moves go down. That is the binomial coefficient "`n - 1 + k` choose `k`".

### One second at a time

Now build that count. Going from second `i - 1` to second `i` adds one move down to every route. The picture below does this from second 1 to second 2.

<figure data-figure="new-down"></figure>

A shorter route has `n - 2 + i` moves, so the new one can go in `n - 1 + i` places. The longer route has `i` moves down, and any of them could be the new one. So each longer route is made exactly `i` times. Multiply by `n - 1 + i`, then divide by `i`.

The picture below runs this on the same example. Compare it with the first grid: only the last column is filled.

<figure data-figure="last-column"></figure>

### Dividing when only the remainder is kept

The true count soon gets huge, so we keep only its remainder modulo 1000000007. But dividing a remainder by `i` gives the wrong answer. Small inputs never reach the modulus, so they hide it. With `n = k = 30` the mistake shows.

The modulus is a prime, `p`. For a prime, `i^(p - 2)` undoes a multiplication by `i`, as long as `i` isn't a multiple of `p`. Here `i` is at most 1,000. This number is the modular inverse of `i`, and it comes from Fermat's little theorem. So multiply by the inverse instead of dividing.

### Cost

There are `k` steps. Each finds one inverse by repeated squaring, about 30 rounds, so the time is O(k log p). Only a few numbers are kept, so the space is O(1). In C++ and Java the products need a 64-bit integer.

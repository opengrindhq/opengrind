You have `k` identical eggs and a tower of `n` floors, numbered from 1 to `n`. There is a hidden floor `f`, with `0 <= f <= n`:

- An egg dropped from any floor above `f` breaks.
- An egg dropped from floor `f` or lower survives.

So `f` is 0 if an egg breaks from every floor, and `n` if it breaks from none.

<figure data-figure="question"></figure>

For each drop, you choose a floor and drop an egg from it. If the egg breaks, it is gone. If it survives, you can use it again.

Return the fewest drops that are always enough to find `f`, even with the worst luck.

## Constraints

- `1 <= k <= 100`
- `1 <= n <= 10^4`

You have two identical eggs and a building with `n` floors, numbered from 1 to `n`. There is a hidden floor `f`, with `0 <= f <= n`:

- An egg dropped from any floor above `f` breaks.
- An egg dropped from floor `f` or lower survives.

So `f` is 0 if an egg breaks from every floor, and `n` if it breaks from none.

<figure data-figure="question"></figure>

For each drop, you choose a floor, and you see what happens before you choose the next one. An egg that breaks is gone. An egg that survives can be used again.

Return the fewest drops that are always enough to find `f`, even with the worst luck.

## Constraints

- `1 <= n <= 1000`

## Build every row

The rule tells us how to go down the table, but we want one symbol deep inside it. The simplest way is to build the rows one by one, then read position `k` of row `n`.

Look at the rule again: `0` becomes `01` and `1` becomes `10`. In both, the first symbol of the pair is a copy of the one it replaces. The second is a flip, the opposite symbol.

The picture below builds the second example, `n = 4` and `k = 6`. Each circle holds a symbol, and the pair that replaces it hangs under it.

<figure data-figure="build-rows"></figure>

This is correct, but every row is twice as long as the one above. Row 30 has 536,870,912 symbols, and we want one. That is O(2^n) time and O(2^n) space.

## Walk back up to row one

In the picture, the green circle hangs from one circle above it. That circle hangs from one circle too, and so on up to row 1. **Only the circles on that path decide the answer.**

So start at position `k` of row `n` and climb. The two circles of a pair stand at an odd position and then an even one. That tells us two things without building anything:

- **Where the circle above is.** Positions 5 and 6 both hang from position 3. In general it is `(k + 1) / 2`, rounded down.
- **What the line means.** An odd `k` is a copy of the circle above. An even `k` is a flip of it.

We don't know any symbol until we reach row 1. But we can remember whether the answer is the same as the circle we stand on, or its opposite. The code keeps this in `flips`: 0 for the same, 1 for the opposite. Each even position switches it.

The picture below climbs from the same circle. This time each circle shows its position, because its symbol is unknown. Watch the two boxes under the tree: they show what `flips` says at each step.

<figure data-figure="walk-up"></figure>

Row 1 holds `0`. So "the same" means the answer is 0 and "the opposite" means it is 1. That is exactly the value of `flips`, so the code returns it.

### Why it's correct

At every step, `flips` is true of the circle we stand on. At the start that circle is the answer, so they are the same. Climbing from a copy changes nothing. Climbing from a flip switches same and opposite. When we reach row 1, the relation still holds, and there the symbol is known.

It is tempting to stop after one step and answer from `k` alone: odd gives 0, even gives 1. For `n = 6` and `k = 3` that returns 0. Position 3 is a copy, but of position 2, which is a flip. The answer is 1.

### Cost

Each step climbs one row, so there are `n - 1` steps, 29 at most. That is O(n) time. We keep only the row, the position and `flips`, so it is O(1) space.

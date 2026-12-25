## Track every reachable cell

There are eight ways to move each second, so the number of routes explodes. After only 10 seconds there are over a billion. We need to know where the walker can end up without listing routes.

Many routes end on the same cell. So keep only the set of cells the walker can be on. Each second, replace it with every cell one move away from a cell in the set. After `t` seconds, look for the target in it.

The picture below goes from (1, 1) to (3, 3) with `t = 2`. Watch the start cell as the blue cells spread.

<figure data-figure="every-cell"></figure>

This is correct, because the set holds every cell reachable in exactly that many moves. But it grows. After `s` seconds the square is `2s + 1` cells wide, so it holds about `4s²` cells. Adding up all the seconds gives O(t³) time, and the last square takes O(t²) space. With `t` near a billion, it never finishes.

## Measure the gaps, then compare with t

Look at the blue cells again. From second 2 on, they are a full square around the start. The target is inside when it is at most `t` columns away and at most `t` rows away. We can check that without walking.

Call the distance in columns the x gap, and the distance in rows the y gap. A diagonal move closes a unit of both at once. So the smaller gap closes on the way, and the larger gap sets the time. The picture below measures both on the first example.

<figure data-figure="two-gaps"></figure>

This distance, the larger of the two gaps, is called the Chebyshev distance. If `t` is smaller, the answer is `false`: one move closes at most one unit of the larger gap.

### Spare seconds

If `t` is bigger, the walker has seconds to spare, and it can't stand still. The picture below shows that any single move can also be made in two seconds.

<figure data-figure="spare-second"></figure>

Each spare second splits one more move into two. So every `t` from the larger gap up works, as long as the route has a move to split.

### Starting on the target

When the start is the target, both gaps are 0. The shortest route has no moves, so there is none to split. With `t = 0` the walker hasn't moved, so the answer is `true`. The picture below shows what happens after that.

<figure data-figure="same-cell"></figure>

So when both gaps are 0, the answer is `true` for every `t` except 1. This is the hole you saw in the blue square at second 1.

### Traps

- **Skipping the special case.** From (5, 5) to (5, 5) with `t = 1`, the larger gap is 0, so a bare comparison says `true`. The answer is `false`.
- **Adding the two gaps.** From (1, 1) to (3, 3) the sum is 4, but two diagonal moves are enough.
- **Using the straight-line distance.** From (1, 1) to (4, 4) it is about 4.24, but three diagonal moves are enough.
- **Leaving out the absolute value.** From (9, 9) to (3, 4) both differences are negative. Any `t` then looks big enough, but the walker needs 6 seconds.

### Cost

Two subtractions and a few comparisons, whatever the size of `t`. That is O(1) time and O(1) space.

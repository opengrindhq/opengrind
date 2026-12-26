You have a ladder with rungs at the heights listed in `rungs`, from lowest to highest. You start on the ground, at height 0, and want to reach the highest rung.

In one climb you move from where you stand to the next rung above. You can do it only when that rung is at most `dist` higher.

<figure data-figure="question"></figure>

You may add new rungs at any positive integer height that has no rung yet. The rungs you are given stay where they are.

Return the fewest rungs you must add to be able to reach the highest rung. If you can already reach it, return `0`.

## Constraints

- `1 <= rungs.length <= 10^5`
- `1 <= rungs[i] <= 10^9`
- `rungs` is strictly increasing
- `1 <= dist <= 10^9`

You have a ladder with rungs at the heights listed in `rungs`, from lowest to highest. The ground is at height 0.

You start on the ground and want to reach the highest rung. In one climb you can move from where you stand to the next rung above, but only when the height difference is at most `dist`. Where you stand is the ground at first, and then each rung you have reached.

You may add extra rungs at any positive whole-number height where no rung exists yet. Return the fewest rungs you must add so that you can climb to the highest rung.

## Constraints

- `1 <= rungs.length <= 10^5`
- `1 <= rungs[i] <= 10^9`
- `rungs` is strictly increasing
- `1 <= dist <= 10^9`

## Pattern

Find the bar that each leading group of values sets, then take the highest bar.

## Key insight

Units only move left. So the first few values always hold the same total between them, and that total cannot be spread thinner than its average. The largest of those rounded-up averages is the answer.

## Questions that lead there

1. The first value can never give anything away. What is the least the answer can be?
2. Take the first two values as a group. What is the least their larger value could be?
3. Do the same for the first three values, and so on. Which group sets the highest bar?
4. Why can the bar not be lower than that group's rounded-up average?
5. So what do you compute for each group, and what do you do with the results?

## Traps

- **Using the whole array's average.** Ask: "Can the first value give anything away?" Let them run `front-heavy-trap`, and `tail-units`.
- **Rounding down.** Ask: "Can two values share 3 units with both at most 1?" Let them run `pair-floor-trap`.
- **Taking the largest value.** Ask: "Can units move right into the place of a big value?" Let them run `zeros-then-spike`.

## Prerequisites

- Running totals over an array.
- Rounding a division up.

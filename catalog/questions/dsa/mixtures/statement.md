A row of potions stands in a line. Potion `i` has color `colors[i]`, a whole number from 0 to 99.

You merge the potions down to a single potion. Each step, pick two potions that stand next to each other in the row, with colors `a` and `b`. They turn into one potion of color `(a + b) % 100`, placed where the two stood. That merge makes `a * b` smoke, using the colors before the merge.

Return the least total smoke needed to merge all the potions into one. If there is only one potion, no merging is needed.

## Constraints

- `1 <= colors.length <= 100`
- `0 <= colors[i] <= 99`

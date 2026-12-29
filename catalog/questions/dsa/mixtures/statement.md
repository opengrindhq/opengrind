A row of potions stands in a line. Potion `i`, counting from 0, has color `colors[i]`, a whole number from 0 to 99.

You merge the potions until one is left. Each step takes two potions that stand next to each other, with colors `a` and `b`:

- They turn into one potion of color `(a + b) % 100`, standing where the two stood.
- The merge makes `a * b` smoke, from the colors before the merge.

Return the least total smoke needed to merge the whole row into one potion. A single potion needs no merging, so it makes 0 smoke.

<figure data-figure="question"></figure>

Colors can repeat. The potions can't be reordered.

## Constraints

- `1 <= colors.length <= 100`
- `0 <= colors[i] <= 99`

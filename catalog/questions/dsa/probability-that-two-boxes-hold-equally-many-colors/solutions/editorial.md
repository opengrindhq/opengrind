## Try every split of the balls

Eight colors of six balls make 48 balls. The number of shuffles is far too large to list.

The order inside a box doesn't matter, though. Only which balls land in box one does. With `total` balls, box one gets `n = total / 2` of them, and every set of `n` balls is equally likely. So count the sets where the boxes match, and divide by the number of all sets.

A box's colors depend only on how many balls of each color it gets. So choose those counts, one for each color. Skip a choice that doesn't add up to `n`.

One choice can stand for several sets. If color C has two balls, taking one of them can be done in 2 ways, because either could be the one. Taking `c` balls out of `count` can be done in `comb(count, c)` ways, the binomial coefficient. Multiply these numbers over the colors.

The picture below runs `balls = [1, 1, 2]`. Watch the six pairs at the bottom: each choice covers as many pairs as it has ways.

<figure data-figure="every-choice"></figure>

Counting each choice once instead gives 0.5 for `balls = [2]`. The answer there is 1.

### Cost

A color with `balls[i]` balls has `balls[i] + 1` possible counts. Eight colors of six make 7^8 choices, about 5.8 million, and each new color multiplies that again. The time is O(k × product of all `balls[i] + 1`). The space is O(k), for the choice being tried.

## Walk the colors with a state table

Look at the two middle rows of the grid above. One puts B in box one and the other puts A there. After that, both have one ball in box one and one color in each box. Whatever C does next, the two end the same way.

So we don't need to remember which balls were taken. Three numbers are enough:

- `taken`, the balls in box one so far
- `d1`, the colors in box one
- `d2`, the colors in box two

Keep one table line for each set of three, with the number of ways to reach it. Place the colors one at a time. For each line, try every count `c` of the next color that still fits in box one:

- `taken` grows by `c`.
- `d1` grows by 1 if `c > 0`.
- `d2` grows by 1 if some of the color is left over.
- The ways are multiplied by `comb(count, c)`.

If the new line is already in the table, add the ways to it. This is dynamic programming over the colors.

The picture below runs the same balls. Watch the line that B reaches twice. C then continues three lines, where the grid above had four rows.

<figure data-figure="one-line"></figure>

At the end, only lines with `taken == n` fill box one. Add the ways of those where `d1 == d2`, and divide by `comb(total, n)`. Here that is 4 / 6.

### Why it's correct

Every choice of counts follows one path through the table, so none is missed or counted twice. Joining two paths is safe, because the colors still to come only change the three numbers. They never look at how those numbers came about.

Each color must be checked for both boxes. Adding 1 to both counts for every color makes them always equal. On `balls = [3, 1]` that returns 1, but the answer is 0. Box one gets two balls, so one box always ends up with a single color and the other with two.

### Cost

There are at most `(n + 1) × (k + 1)²` lines, and each tries at most `max balls + 1` counts for each of `k` colors. The time is O(k × n × k² × max balls), and the space is O(n × k²) for two tables. For eight colors of six, the table never holds more than 271 lines, against 5.8 million choices.

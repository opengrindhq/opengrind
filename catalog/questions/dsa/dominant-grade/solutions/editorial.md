## Deal the grades into two piles

The highest grade in the string isn't always the answer. In `EEDAF` the `A` ranks highest, but it stands alone against four low grades. So we can't pick a grade until we know which side has more.

The plain way is to separate the sides first. Put every high grade in one pile and every low grade in another. Then compare the sizes and look through the bigger pile for its highest grade.

The picture below deals the fourth example, `FCBDC`. Watch the two piles grow, then see which one is searched.

<figure data-figure="deal"></figure>

If the piles are the same size, look through the whole string instead.

One detail is easy to flip. `A` is the highest grade but the smallest letter, so the highest grade is the **minimum** character.

Dealing and searching each touch every grade at most once, so this is O(n) time. The piles hold every grade between them, so it is O(n) space. For 100,000 grades, we store 100,000 letters to return one.

## Keep two counts and the best grades

Look at what a pile was used for: its size and its highest grade. Everything else in it was never read. Both facts can be kept up to date as each grade arrives, so we don't need the piles.

So read the string once and keep:

- a count for each side
- the highest grade seen on each side
- the highest grade seen in the whole string, for a tie

Before any grade arrives, each highest grade holds `Z`. It comes after every real grade, so the first grade to arrive replaces it.

The picture below reads the second example, `EEDAF`. Watch `A` arrive: it becomes the highest of all, and still loses.

<figure data-figure="keep"></figure>

The winner is known only at the end, so we keep the best of both sides until then. Returning the highest of all without comparing the counts gives `A` here, but the answer is `D`.

### When the sides tie

The next picture reads the first example, `CCBDDF`, where the counts end level.

<figure data-figure="tie"></figure>

A tie needs its own case. Code that checks only "does high have more?" sends a tie to the low side. On `CCCCFFFF` it returns `F`, but the answer is `C`.

### Why it is correct

Every grade adds one to exactly one count, so the final counts are the true sizes. A highest grade changes only when a higher one arrives, so at the end it is the highest of its side. The rules ask for nothing else, and the order of the grades never matters.

### Cost

Each grade takes a few comparisons, so this is O(n) time. We store two counts and three letters however long the string is, so it is O(1) space.

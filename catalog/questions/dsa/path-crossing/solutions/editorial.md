## Scan the visited list

The letters say how the walker moves, but the question is about where the walker stands. A walk can come back to an old square long after it left, and from another side. So looking at the letters alone won't do.

Turn each letter into a square first. Keep `x` and `y`, starting at `(0, 0)`. North adds one to `y`, south takes one away, east adds one to `x`, and west takes one away.

Then keep a list of every square visited, with the origin already on it. After each step, compare the new square with the list, one entry at a time. A match means the walker has been here before. No match means the square is new, so it joins the list.

The picture below runs this on the fourth example. Watch the triangle of comparisons: each step fills one row of comparisons, and the rows keep getting longer.

<figure data-figure="scan"></figure>

It is correct, because every new square is compared with every earlier one until a match turns up. But six steps already took 18 comparisons. A walk of 10,000 steps that never crosses takes about 50 million. That is O(n²) time, with O(n) space for the list.

## Remember visited squares in a set

Each step asks only one thing: have I been on this square before? It doesn't matter when, or which place on the list the square has.

A set answers exactly that. It holds values without order, and it tells you whether a value is in it without going through the others. So one lookup replaces a whole row of comparisons.

The picture below walks the same path. Watch the set grow by one square a step, until the sixth step asks for a square that is already there.

<figure data-figure="lookup"></figure>

### Why nothing is missed

Before each step, the set holds every square visited so far, the origin included. So if the new square is in the set, the walk has crossed itself. If no step ever finds its square there, all the squares are different, and the answer is `false`.

Two details make this work:

- **The origin goes in before the first step.** Without it, `NS` returns `false`, though the walker ends back on the start.
- **Ask first, then add.** If you add the new square first, it finds itself, and every walk looks like a crossing.

### Why the letters alone can't tell

It is tempting to look for a step that undoes the one before it, such as `N` then `S`. But `NESW` goes round a small loop and comes home, and no step undoes the one before.

It is just as tempting to say that any `N` and `S` in one path must meet. They don't when the walk has moved sideways in between, as the picture below shows on `NEES`.

<figure data-figure="no-crossing"></figure>

### Cost

Each step does one lookup and at most one insert. Both take constant time on average, so the walk takes O(n) time. The set can hold one square for every step and the origin, so the space is O(n).

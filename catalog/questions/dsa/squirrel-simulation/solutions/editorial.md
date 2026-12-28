## Try every nut first

Every nut ends up at the tree, but the squirrel doesn't start there. So one nut, the first, costs a different amount from all the rest. We don't know which nut to give that place to.

The simplest way is to try each one. The first nut costs the walk from the squirrel plus the carry to the tree. Every other nut costs a round trip from the tree. Add them up, and keep the smallest total.

There are no walls, so the distance between two cells is the gap in rows plus the gap in columns. This is called the Manhattan distance.

The picture below runs this on the last example. Each step fills one row of totals.

<figure data-figure="every-first-nut"></figure>

It is correct, because every choice is tried. But 5,000 nuts mean 5,000 rows of 5,000 sums, or 25 million. That is O(k²) time for `k` nuts, and O(k) space for one row.

Now read the table by columns. Nut A costs 4 in every row but its own. The other columns do the same: each nut keeps one number except in its own row. So each row is the same list of round trips with one number changed. We add up the same round trips again and again.

## Add the round trips once, then swap one

Price every nut as a round trip from the tree. That sum doesn't depend on which nut goes first.

Going first changes one thing about a nut: its trip out starts at the squirrel, not at the tree. The carry back stays the same. So the total changes by `walk - toTree`, the squirrel's distance to the nut minus the tree's distance to it.

One pass is enough. For each nut, add its round trip to the total, work out its change, and keep the lowest change. The answer is the total plus that lowest change.

In the picture below, blue is the trip from the tree and orange is the walk that would replace it. Watch the bottom row for the lowest number.

<figure data-figure="one-pass"></figure>

The round trips add up to 30. C has the lowest change, 2 - 5 = -3, so the answer is 27. That matches the best row of the first picture.

### Why nothing is missed

Exactly one nut goes first, and the order of the others never matters. So there are only `k` possible totals. Each is the same sum of round trips plus one nut's change, so the lowest change gives the lowest total.

The nut nearest the squirrel is not always the one. A is only 1 step from the squirrel, but it is close to the tree too, so going first cuts just 1 move. Now take one row with the tree at column 0, the squirrel at column 5, and nuts at columns 4 and 7. Starting with the nearest nut, at column 4, gives 19. Starting with the other gives 17.

Even the lowest change can be above 0, when every nut is closer to the tree than to the squirrel. Some nut must still go first, so we add the lowest change even then. Starting `best` at 0 would skip that cost. Take a 2 × 2 grid with the tree at `[0, 0]`, the squirrel at `[1, 0]` and one nut at `[0, 1]`. The code would return 2, but the answer is 3.

### Cost

Each nut takes a few subtractions, so this is O(k) time. We keep only the total and the lowest change, so it is O(1) space. The size of the grid doesn't matter.

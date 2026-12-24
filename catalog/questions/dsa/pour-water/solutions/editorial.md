## Drop each unit and look both ways

Each unit changes the ground for the next one. A dip that catches the first unit may be full when the fifth arrives. So we can't work out where all the water goes at once.

But one unit alone is easy to place. The volume is at most 2,000, so we can pour the units one by one.

### One unit

A unit lands on column `k`. Walk left from there while the next column is no higher than the one you are on. Water flows across level ground and falls, but it never climbs. So the first higher column ends the walk, and everything behind it is out of reach.

On the way, remember the lowest column seen. Then make the same walk to the right.

Now apply the rules. If the best on the left is lower than column `k`, the unit goes there. Otherwise try the best on the right. Otherwise it stays.

The picture below follows two units, one step of a walk at a time. The first finds the right side deeper, but still goes left. The second finds the left filled up.

<figure data-figure="two-units"></figure>

### Every unit

Keep a list of levels, which starts as a copy of the heights. When a unit settles, add one to that column's level. The next unit walks on these levels, so the water already poured counts as ground.

The picture below pours seven units on the same ground. Watch the right side fill up: column 5 first, then column 6 beyond it.

<figure data-figure="every-unit"></figure>

This is a simulation: we follow the rules exactly, one unit at a time.

### Why it's correct

A walk visits every column the unit can reach on that side, and no others. So the lowest column it remembers is the lowest one possible. The levels are updated after every unit, so each walk sees the row as it really is.

Three small choices matter:

- **Cross level ground.** The walk goes on when the next column is equal, not only when it is lower. On `heights = [0, 5, 5, 4, 6]` with one unit at column 2, the 0 is behind a level column. Stop there and the unit wrongly goes right.
- **Replace the best only when strictly lower.** Then the closest of several equally low columns wins, as the rules ask.
- **Don't compare the two sides.** Left wins whenever it is lower than column `k`, however deep the right is.

### Cost

One unit's two walks cover at most the whole row, so a unit takes O(n) time. All the units take O(volume × n) time. At the limits that is about 200,000 steps. The list of levels takes O(n) space.

## Walk the group, then paint its border

Painting is easy. The hard part is knowing which squares to paint, because painting one changes what its neighbors see.

Start with the group. Color alone doesn't decide it: a square of the right color may sit in a separate group. So walk out from the chosen square. Look at its four sides, and each side of the same color is a new square of the group. That square waits its turn in a queue, a list where the oldest entry leaves first. Mark a square as seen when it joins, so it never joins twice.

The walk looks at all four sides of every square. That is also all we need to spot the border. If all four sides have the group's color, no step from there leaves the group, so the square is inside. If fewer than four match, a side is off the grid or has another color. That is a border square.

One rule keeps those checks honest: **decide every square before you paint any.** So we write each border square on a list, and paint the list when the walk ends.

The picture below runs this on the first example, one square at each step. The close-up shows the four sides of the square being checked, with 0 for off the grid. Watch the middle square, the only one with four matching sides.

<figure data-figure="walk"></figure>

Walking outward with a queue like this is a breadth-first search, and filling a group this way is often called flood fill. A stack, or a function that calls itself, finds the same squares in another order.

### Why not paint at once

It is tempting to skip the list and paint each border square when we find it. The picture below makes only that change. Watch the middle square again: its sides are no longer what they were.

<figure data-figure="paint-early"></figure>

The square above the middle and the square to its left were painted first. The middle now has two sides that don't match, so it is painted by mistake. The test `paint-walk-trap` catches this on a grid of one color.

### Why it is correct

Every square that joins the queue shares a side with a group square and has its color, so it belongs. None is missed either. Any path through the group is followed one square at a time, since each square looks at all its sides.

The grid doesn't change during the walk. So each check sees the original colors, and the order of the squares can't matter. If the new color equals the old one, painting changes nothing and the walk still ends, because it relies on the seen marks.

Checking only for the edge of the grid is a near-miss. In `ring-with-middle` the group never touches that edge, yet every one of its squares is on the border.

### Cost

Each square joins the queue at most once and looks at four sides. Painting visits each listed square once. That is O(m × n) time.

The seen marks, the queue and the list each hold at most one entry for each square, so space is O(m × n).

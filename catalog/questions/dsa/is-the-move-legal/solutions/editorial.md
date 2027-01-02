## Try every stone as the other end

A legal move needs a whole line to be right: both ends, and everything between them. Looking at one neighbour is not enough to know.

One end of the line is the new stone. So the other end is a stone of the same color that is already on the board. The simplest way is to try each of those stones. For each one, ask three things:

1. Is it in a straight line with the new stone? It is when the row distance or the column distance is 0, or the two distances are equal in size.
2. Is there at least one cell between the two?
3. Does every cell between hold the other color?

The picture below does this on the fourth example, where the new stone is black. Watch why each black stone is ruled out.

<figure data-figure="possible-ends"></figure>

This is correct, because every possible other end is tried. But most of the work is wasted. It reads all 64 cells to list the stones, and some of those stones aren't even in line. Then it reads the cells between from scratch for each one.

## Walk each direction from the new stone

**The line starts at the new stone, so start there too.** In any direction, the cells between must be stones of the other color. So walk while you see that color. The cell that stops the walk decides everything:

- **The edge of the board or a free cell:** nothing closes the line.
- **The new stone's own color:** the line is closed. It counts only if the walk passed at least one stone.

The picture below walks the same example. Compare the walk left with the walk right. Left passes more white stones, but only right ends on a black one.

<figure data-figure="walks"></figure>

A direction is a pair `(dr, dc)`: how the row and the column change with each move. Each is -1, 0 or 1. That makes nine pairs, and `(0, 0)` stays in place, so skip it. One loop then serves all eight directions.

### Why nothing is missed

Every line from the new stone goes in one of the eight directions, and we try them all. In one direction, the walk can stop in only one place. Going past a free cell, or past a stone of the new color, would put a wrong cell between the ends. So each direction has at most one possible other end, and the walk finds it.

### Two slips to avoid

**Looking a fixed distance.** It's tempting to check the next cell and the one after it. On `two-stones-between`, the line holds two white stones, so that check misses it.

<figure data-figure="next-two"></figure>

**Accepting a neighbour of the same color.** In `example-2`, the diagonal neighbour is already black, like the new stone. The walk stops on it at once, having passed nothing. Code that doesn't check `passed > 0` answers `true`, but the answer is `false`.

### Cost

The eight directions hold at most 27 cells together, when the new stone is near the middle. The board never grows, so the time is O(1), and so is the space.

The first approach is O(1) here too, but it always reads at least 64 cells. On an n by n board the gap would show: the walks take O(n) time, and trying every stone takes O(n²).

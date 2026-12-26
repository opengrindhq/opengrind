## One pass over the intervals

An interval that overlaps the removed range is not simply gone. It may keep a piece on one side, a piece on both sides, or nothing.

The simplest way to be sure is to cut the line into steps of length 1. Go through each interval step by step, throw away the steps inside the removed range, and join the ones left. That works, because all the ends are integers. But an interval can be 2 billion long, so it can mean 2 billion steps for a single interval.

Those steps are wasted work, because only the ends matter. **What stays of an interval lies before the removed range or after it, so one interval leaves at most two pieces.** Two comparisons find them:

- **Left piece.** If the interval starts before the removed range starts, keep the piece up to there.
- **Right piece.** If the interval ends after the removed range ends, keep the piece from there on.

The picture below cuts 3 to 4 out of the interval 2 to 5. Watch the green bars appear, one for each check.

<figure data-figure="split"></figure>

So the whole list needs one pass, with the same two checks for each interval. The next picture runs it on the first example. Each interval there has a different result.

<figure data-figure="walk"></figure>

At the largest size, that is 10,000 intervals and 20,000 comparisons.

### Why the pieces are right

A left piece ends at the earlier of two places: the interval's own end, and the start of the removed range. So it never enters the removed range, and never runs past the interval. A right piece starts at the later of the interval's start and the end of the removed range, for the same reason.

Each check uses `<`, never `<=`. So a piece always starts before it ends, and no piece has length zero. When the interval lies inside the removed range, both checks fail and nothing stays. An interval that only touches the removed range passes one check and stays whole.

A left piece comes before the right piece of the same interval, and the intervals are already in order. So the result needs no sorting.

### Three traps

**Dropping an interval whole.** An overlap does not mean that all of it goes. The picture below shows this wrong rule on three intervals, with 5 to 45 removed.

<figure data-figure="drop-whole"></figure>

**Stopping after the left piece.** An interval can have both. With `else if` for the second check, removing 3 to 4 from 2 to 5 loses the piece 4 to 5.

**Forgetting the interval's own end.** Take the interval 0 to 1, with 5 to 6 removed. It starts before 5, but its left piece must end at 1. Without the "earlier of" step, we would return 0 to 5.

### Cost

Each interval takes two comparisons, so `n` intervals take O(n) time. The result holds at most one piece more than the input. Only an interval that reaches past both ends of the removed range gives two, and there can be just one such interval. So the result takes O(n) space, and the pass itself needs only a few variables.

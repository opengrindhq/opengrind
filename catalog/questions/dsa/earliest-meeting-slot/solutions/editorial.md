## Try each possible start

The new meeting could start at any minute of the day. Checking all of them against every meeting is a lot of work, and most of those checks are wasted.

Suppose the new meeting fits somewhere. Slide it earlier until something stops it. It stops at minute 0 or at the end of another meeting. So the earliest fit always starts at one of those places.

That leaves at most n + 1 starts for n meetings. Try them from the earliest, and check each one against every meeting. The picture below does this on the fourth example.

<figure data-figure="try-starts"></figure>

Two meetings share time when each starts before the other ends. In code, that is `start < finish and candidate < end`. Both signs are strict, so meetings that only touch don't clash. A start whose meeting would run past 1440 can't be used, and neither can any later one.

Each of the n + 1 starts may need n checks, so the time is O(n²). For 100,000 meetings that can be 10 billion checks. The list of starts takes O(n) space.

## Sweep by start time

Every try above looks at the whole list again, because a clash could be anywhere in it. If we take the meetings in order of start, one number can stand for all the meetings already passed.

Keep a **cursor**: the earliest start not ruled out yet. It begins at 0. For each meeting, measure the gap, `start - cursor`.

- **The gap is long enough.** Return the cursor.
- **It is too short.** Any start from the cursor up to this meeting's end would run into this meeting. Move the cursor to that end, unless the cursor is already past it.

Watch what each meeting rules out in the picture below. The second one rules out nothing.

<figure data-figure="walk"></figure>

After the last meeting, one stretch is left: from the cursor to 1440. If that holds the new meeting, return the cursor. Otherwise return -1. The next picture is the second example, where nothing is left.

<figure data-figure="no-room"></figure>

### Why it is correct

The cursor only passes starts that would hit a meeting, so no earlier answer is missed. When a gap is long enough, the meetings already passed have all ended by the cursor. Every meeting still to come starts at the gap's end or later. So nothing can be in the way.

### The slip to avoid

A short meeting can sit inside a long one. The picture below sets the cursor to each meeting's own end, even when that is earlier.

<figure data-figure="forgets"></figure>

Take the larger of the two: `cursor = max(cursor, end)`. The hidden test `nested-trap` catches this slip.

### Cost

Sorting takes O(n log n) time, and the walk looks at each meeting once. The sorted copy takes O(n) space.

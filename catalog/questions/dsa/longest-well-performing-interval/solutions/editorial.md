## Check every interval

An interval that is not good can become good again as days are added. So we can't stop at the first bad day.

The simplest way is to try every interval. Skip the first `i` days and start on the next one. Then add days one at a time and keep a score: +1 for a tiring day, −1 for any other. Whenever the score is above 0, the interval is good.

The picture below does this on `[8, 9, 3, 2, 10, 12, 4]`. Its grid has a cell for every interval. Each step fills one row, and green marks the longest good interval in it.

<figure data-figure="every-interval"></figure>

This is correct, because no interval is skipped. But 10,000 days make about 50 million intervals. That is O(n²) time, which is too slow, and O(1) space.

## Running totals and a stack of starts

Each start above added up the same days again. Linear time is enough if we keep the total after every day. Let `score[i]` be the total after `i` days, with `score[0] = 0`.

Watch the line in the picture below: up for a tiring day, down for any other.

<figure data-figure="totals"></figure>

**An interval is good exactly when the line ends higher than it started.** So we want two points, the later one higher, as far apart as possible.

### Which starts matter

Take point 2 on the line, at total 0. Point 1 is earlier and lower. Any end above point 2 is also above point 1, and that interval is longer. So point 2 is never the best start.

A point is worth starting from only if it is lower than every point before it. The picture below finds those starts. Each other point loses its whole row.

<figure data-figure="useful-starts"></figure>

Each start is lower than the one before. So the last start kept is always the lowest, and the easiest to beat.

### Pairing them with ends

Walk the ends from the last point back, so far ends come first. Each end `j` tries the lowest start left:

- **The end is above the start.** The interval has `j - start` days. No later end was above this start, so this is its longest. Drop it and try the next start.
- **The end is not above it.** Every other start left is higher still, so go to the next end.

The picture below runs this. Two intervals are measured, and all the others are ruled out.

<figure data-figure="scan-ends"></figure>

We add starts at one end of a list and take them off the same end, so they form a stack. Its totals only fall from bottom to top, which makes it a monotonic stack.

One end can take off several starts. The picture below shows it on `[0, 9, 9]`.

<figure data-figure="several-starts"></figure>

### Why nothing is missed

The longest good interval must begin at a start, because any other point has an earlier one, no higher, that gives a longer interval. Each start is paired with the last end above it. A start with no higher end after it may meet a higher point before it. Then `j - start` is negative, and `best` ignores it.

A sliding window looks simpler, but it fails here. On `[0, 9, 9]` it drops the first day, because that day alone is not good. It returns 2, and the right answer is 3.

### Cost

Each point is added at most once and taken off at most once. Each end also makes at most one check that fails. So the time is O(n).

The totals take O(n) space. So do the starts, when no day is tiring and the line only falls.

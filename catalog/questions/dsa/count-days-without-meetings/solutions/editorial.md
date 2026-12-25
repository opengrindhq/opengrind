## Mark every meeting day in a set

Meetings overlap, so their lengths don't say how many days they cover together. One day may sit inside many meetings, and it must count once.

The simplest way is to look at every day of every meeting and put it in a set, which keeps each value only once. The days in the set are the covered days. The rest of `days` are free.

The picture below does this for the first example. Watch the bottom row when day 3 comes round a second time.

<figure data-figure="mark"></figure>

It is correct, but the work follows the lengths of the meetings. With 100,000 meetings of up to a billion days each, that can be 10^14 steps. The set can also grow to a billion days. Time is O(total length of the meetings), and space is at most the same.

## Count the covered days block by block

A meeting's length takes one subtraction: `end - start + 1`, where the 1 is there because both ends count. So why not add up the lengths and never look at a day? The picture below tries it on 8 days with meetings `[3, 5]` and `[4, 6]`.

<figure data-figure="lengths"></figure>

Shared days are counted twice. We can still use lengths, but only of stretches that share no day. Call such a stretch a **block**: covered days in a row, from one or more meetings.

The next picture, on the third example, shows when a block is safe to count.

<figure data-figure="gap"></figure>

Sorting by start is what makes this work. When a meeting starts after the block's end, every meeting after it does too. So the block is finished, and one subtraction counts it.

Sort the meetings by start, then take them in turn, keeping only the current block:

- **The meeting starts on or before the block's end.** It joins. The end becomes the larger of the two ends.
- **It starts after the end.** Add the block's length to the covered days, and open a new block with this meeting.

After the last meeting, add the block that is still open. The answer is `days` minus the covered days. The picture below walks the first example.

<figure data-figure="walk"></figure>

### Why it is correct

A joining meeting starts inside the block, so the block stays one unbroken stretch of covered days. A new block opens only after the old one ends, so no two blocks share a day. Every meeting is in some block. So each covered day is counted exactly once.

A meeting that starts the very next day, such as `[3, 4]` after `[1, 2]`, opens a new block. The two blocks share no day, so the count is still right.

### The slip to avoid

A meeting can sit wholly inside the block and end before it does. The picture below copies the new end every time, on 12 days with `[1, 10]`, `[2, 3]` and `[4, 5]`.

<figure data-figure="shrink"></figure>

Always keep the larger end.

### Cost

Sorting takes O(n log n) time for n meetings, and the walk adds O(n). Nothing depends on `days` or on how long a meeting is. The sorted copy takes O(n) space.

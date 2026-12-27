## Window counts, then sort

Counting names is easy. The hard part is that the last minute keeps moving: each new event brings one name in and may push older ones out.

The plain way starts again at every event. Walk back through the last minute and count each name. That is correct, but it reads the same events over and over. With 100,000 events in the same second, it takes about 5 billion reads.

Most of the minute doesn't change when one event arrives. So keep the counts, and change only what's different.

### What comes in and what leaves

A new event adds one to its name. Then some old events may be out. The cutoff is the new event's time minus 60, and only times after it count.

Events are in time order, so the oldest one we hold is always at the left end. Check that one. If it is too old, take one off its name and move `left` up, then check the next. When the one at `left` is new enough, stop: everything after it is at least as new.

The picture below shows only these drops. Watch the counts: one name stays after a drop, and another disappears.

<figure data-figure="leave"></figure>

### The whole run

Now step through every event. The green band is the minute that ends at the newest event. At each step, a name's count equals its dots in the green.

<figure data-figure="slide"></figure>

This is a **sliding window**, with a hash map of counts for what is inside it.

Why is it safe to forget a dropped event? Times never go down, so the cutoff never moves back. An event that is too old now is too old for good. After the last event, the map holds exactly the counts of the last minute.

### Put the names in order

The counts are ready, but the map is in no useful order. Sort the names by two rules together: higher count first, then the earlier name. The answer is the first three, or all of them if there are fewer.

<figure data-figure="rank"></figure>

### The traps

**Keeping an event exactly 60 seconds old.** With `<` in place of `<=`, times `[0, 60]` with names `a` and `b` return both. The answer is `b` alone.

**Leaving a name in the map at zero.** On times `[0, 1, 2, 500]`, the names `a`, `b` and `c` stay with a count of 0. They fill the empty places after `d`, but the answer is only `d`.

**Dropping one event at most.** The same test breaks an `if` in place of the `while`. The last event makes three others too old at once.

**Sorting by count alone.** Ties then keep whatever order the map gave. In Python, on the picture's example, `view` would take the place of `like`.

### Cost

There is a loop inside a loop, but `left` only moves forward. Each event comes in once and leaves at most once, so counting takes O(n) time with a hash map. The C++ code uses an ordered map, where each update takes O(log d) instead. Sorting `d` different names takes O(d log d) more. The map holds one entry for each name in the window, so the space is O(d).

If you only need the answer once, at the end, you can also count backwards from the last event and stop at the cutoff. The window does more: its counts are right after every event, which is what a live stream needs.

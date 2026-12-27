## Check each start moment

Each interval is easy to read on its own. What's hard is that the answer belongs to a moment, and there may be a billion moments to choose from.

We don't need them all. Between starts, intervals only stop, so the total in use can only stay or fall. It rises only when an interval starts. So the largest total is always reached at some start.

For each start time `t`, add up the counts of the intervals running then. An interval is running when `starts[i] <= t < ends[i]`. The second sign is strict, because an interval that stops at `t` is already gone.

The picture below runs this on the fourth example. In each column, the green cells add up to the total under them.

<figure data-figure="each-start"></figure>

This is correct, but every start asks every interval. That is O(n²) time and O(1) space. With 100,000 intervals it means 10 billion checks, which is too slow.

## Sweep the start and end moments

The brute force builds each total from nothing, although little has changed since the moment before. We would rather keep one total and update it.

An interval changes the total only twice. It adds its count when it starts, and takes the same count away when it stops. The picture below writes down just those two changes for each interval.

<figure data-figure="two-changes"></figure>

Now sort the changes by time and walk through them, adding each to a running total. After all the changes at one time are in, the total is what the running intervals use together. The largest total along the way is the answer. A walk over changes in time order is called a sweep line.

The picture below runs it. Watch time 4, where one interval stops and another starts.

<figure data-figure="walk"></figure>

The largest total is 6, reached at time 4. Brute force asked 16 questions to find it. Here there were 8 changes to add.

### When a stop and a start share a time

An interval doesn't use anything at its end time. So at a shared time, the stop must be added before the start. The total then dips and comes back up, and the two intervals are never counted together.

In the code, each change is stored as time, kind and amount, with kind 0 for a stop and 1 for a start. Sorting compares the time first and then the kind, so stops come first.

The picture below puts the start first instead. The two intervals run from 0 to 5 and from 5 to 10.

<figure data-figure="tie"></figure>

It returns 7, but the most ever in use is 4.

Several starts at one time cause no trouble. Each one only raises the total, so the last of them gives the true sum. Several stops only lower it.

### Cost

There are `2n` changes. Sorting them takes O(n log n) time, and the walk adds each one once, which is O(n). So the whole thing is O(n log n). The list of changes takes O(n) space.

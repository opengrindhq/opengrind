## Check every pair of events

Any two events might be the best pair, but only if they don't clash. The two most valuable ones may share a moment.

The simplest way is to try every pair. Take one event as the first of the pair. Any event that starts after it ends can go second, and we add their values. The total to beat is the best single event, because attending just one is allowed.

The picture below runs this on the fourth example. The grid has a row for each first event and a column for each second one. Watch how much of it is crossed out.

<figure data-figure="every-pair"></figure>

This is correct, because no pair is skipped. But 100,000 events make about 10 billion ordered pairs. That is O(n²) time, with O(1) space. Every row reads the whole list again, only to find the best event that fits.

## Sort by start, then look up the next event

Each row asks one question: what is the best value among the events that start after this one ends? The picture below shows where those events are.

<figure data-figure="tail"></figure>

So sort the events by start. Whichever event goes first, the ones that can go second are a tail of the list, everything from some place to the end. There are only `n` places where a tail can begin, plus the empty tail. We can work out the best value of each tail once and store it.

Fill those values from the right. The best from one place on is the larger of two numbers: that event's own value, and the best stored just to its right.

<figure data-figure="best-from-here"></figure>

An array like this, holding the largest value from each place to the end, is called a suffix maximum.

Now let each event go first. We need the first start that is greater than its end, which is where its tail begins. The starts are sorted, so a binary search finds that place: it halves the range at each look, and needs about 17 looks for 100,000 events. Then add the best value stored there.

Watch the green part of the table below. It is the tail for the blue event, and one stored number answers for all of it.

<figure data-figure="walk"></figure>

### Why nothing is missed

In any pair that fits, one event ends before the other starts. We meet that pair when the earlier one goes first, because the later one is in its tail. The stored value is the best in that tail, so no better second event exists. An event with an empty tail adds 0, which covers attending one event alone.

### Two near misses

It is tempting to take the most valuable event first and then add the best one that fits. The picture below runs that on `[[1, 10, 10], [1, 3, 6], [4, 6, 6]]`.

<figure data-figure="top-first"></figure>

The other slip is searching for the first start that is equal to the end or greater. Both ends are included, so events that touch clash. On `[[2, 6, 4], [6, 9, 7]]` that search returns 11, but the answer is 7.

### Cost

Sorting takes O(n log n) time. Filling the stored values takes one comparison for each event. Then each event does one binary search, O(log n). The total is O(n log n) time. The sorted list and the stored values take O(n) space.

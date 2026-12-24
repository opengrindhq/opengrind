## Compare every pair of times

Any two times could be the closest. And each pair has two gaps, because you can go round the clock either way.

Text such as `23:30` is awkward to subtract. So turn each time into minutes after midnight: hours × 60 + minutes. `23:30` becomes 1410.

Now take a pair. Going straight along the day is one gap, `direct`. Going through midnight is the rest of the day, `1440 - direct`. The shorter one counts. Do this for every pair and keep the smallest.

The picture below runs this on the fourth example. Blue is the straight way, and orange goes through midnight.

<figure data-figure="every-pair"></figure>

This is correct, because no pair is skipped. But 20,000 times make about 200 million pairs. That is O(n²) time, which is too slow, and O(n) space for the minutes.

## Sort the minutes, then compare neighbours

Most of those pairs could never win. Look at the clock below, and watch what happens to a gap that passes over another time.

<figure data-figure="neighbours-only"></figure>

A gap that passes over a time is made of two gaps, neither longer than it. So it can't beat either of them. Only neighbours on the circle need comparing.

Sorting puts the neighbours side by side. One pair is left out: the last time and the first, which meet across midnight. Their gap is `first + 1440 - last`.

The picture below starts with that gap, in orange. Then it measures each pair of neighbours, in blue.

<figure data-figure="neighbours"></figure>

### Why nothing is missed

Every pair is either neighbours, and measured, or has a time between them. In the second case a neighbouring gap is at least as small.

The midnight pair is the usual mistake. On `23:50` and `00:10`, leaving it out returns 1420, but the answer is 20.

Repeats matter too. Two equal times sort next to each other with a gap of 0. Remove repeats first, and `09:15, 09:15, 18:00` returns 525.

### Cost

Sorting takes O(n log n) time, and one pass over the neighbours takes O(n). The minutes take O(n) space.

## Mark each minute of the day

A sort works for any numbers. These are special: a day has only 1440 minutes.

So keep a list of 1440 flags, one for each minute, all unset. For each time, set the flag at its minute. The flags already stand in clock order, so reading them from 0 to 1439 gives the times in order. This is a counting sort that needs only one mark for each value.

Watch the times arrive out of order in the picture below, and come out in order at the end.

<figure data-figure="mark-minutes"></figure>

From there it is the same work as before: the gap through midnight, then each pair of neighbours.

A flag can't show that a time came twice. So check it before setting it. If it is already set, two times match and the answer is 0. The picture below shows this on the second example.

<figure data-figure="flag-taken"></figure>

This check also keeps long lists short. Among 1441 times, two must be equal, so the loop never reads more than 1441 of them.

### Cost

Reading the times is O(n), and reading the flags is always 1440 steps. That gives O(n) time. The flags take the same space however long the list is, so the extra space is O(1).

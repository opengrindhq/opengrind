## Mark every poisoned second

Each strike poisons the same number of seconds. But two strikes that land close together share some of them, and a shared second must count once.

The simplest way is to mark the seconds themselves. For each strike, put every second it covers into a set, a collection that keeps one copy of each value. The answer is the size of the set.

The picture below walks the fourth example, one strike at a time. Watch the bottom line: a second that is marked twice still fills one cell.

<figure data-figure="mark-seconds"></figure>

It is correct, but the work grows with the duration. Here it made 15 marks to count 10 seconds. With 10,000 strikes of 10,000,000 seconds each, that is 100 billion marks. The time is O(n × duration), and the set needs space for every poisoned second.

## Cap each gap at the duration

Marking is slow because it visits seconds one by one. But the strikes come in time order, so we can work out how many seconds each one adds.

Let each strike count only the seconds before the next strike lands. From there on, the next strike has just started the timer again. It covers everything the old poison would have covered, and it counts those seconds itself.

So a strike's own seconds end in one of two ways. The poison runs out, after `duration` seconds. Or the next strike lands, after the gap between the two. Whichever comes first decides, so the strike adds `min(duration, gap)`.

The last strike has no next one, so it always adds its full duration. The code starts the total there.

The picture below runs this on the same strikes. Each row is one strike. The crossed seconds are the ones the next strike takes over.

<figure data-figure="cut-at-next"></figure>

The four pairs show every case. A gap of 1 cuts the poison short. A gap of 3 equals the duration, so nothing is cut. A gap of 0 means two strikes in the same second, and the first adds nothing. A gap of 4 leaves a clean second before the next strike.

### Why it's correct

Take any poisoned second, and the latest strike at or before it. If several land together, take the last of them. That strike covers the second, because no other strike's poison ends later. No later strike has landed yet, so this strike counts it, and no other strike does. Every poisoned second is counted exactly once.

Leaving out either limit breaks it. Adding the full duration every time counts shared seconds twice: strikes at 10 and 11 with a duration of 100 give 200, but the answer is 101. Adding the full gap every time counts clean seconds: strikes at 1, 100 and 1000 with a duration of 5 give 1004, but the answer is 15.

### Cost

There is one subtraction and one comparison for each pair of neighbours, so the time is O(n). The duration no longer matters. Only the total and a few numbers are kept, so the space is O(1).

Summing capped gaps works for any list of equal-length intervals in start order. When the lengths differ, use the general method, merging intervals.

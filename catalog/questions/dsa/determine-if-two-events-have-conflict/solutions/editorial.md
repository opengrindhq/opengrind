## Compare the minutes

Two events can clash in many ways. One can start inside the other, cover it completely, or touch it at a single moment. Writing a case for each is slow, and one is easy to forget.

### The slow way

Walk through the first event minute by minute, and ask if the second event is on at that minute. This is correct, because every time given is a whole minute. A day has 1,440 minutes, so that is up to 1,440 questions for one pair of events. Nearly all of them tell us nothing new.

### Each time as one number

First make the times easy to compare. A time comes in two parts, so join them: the hour times 60, plus the minute. That counts the minutes since the day began. The picture below does this for the first example.

<figure data-figure="to-minutes"></figure>

### Count the ways to miss

There are many ways to clash, but only two ways to miss. The second event lies wholly before the first, or wholly after it. Rule out both, and the events must clash.

Each way takes one comparison:

- `start1 <= end2` means the second event is not wholly before.
- `start2 <= end1` means the second event is not wholly after.

Watch the two grey stretches below. The second event has to fit wholly inside one of them to miss.

<figure data-figure="two-checks"></figure>

### Why two checks are enough

Suppose both checks pass. Take the later of the two starts. Each event starts no later than it ends, and each check says it starts no later than the other one ends. So the later start comes before both ends, or right on one. Both events are on at that moment, and they clash.

If a check fails, one event is over before the other begins, so they share nothing.

This covers an event inside another, and an event that is a single moment. Neither needs a case of its own.

### Why one check is not enough

In `second-starts-late`, the second event begins an hour after the first is over. Watch the first check pass anyway.

<figure data-figure="one-side-fits"></figure>

With the events the other way round, as in `second-ends-early`, it is the first check that fails.

### Why the checks use `<=`

Both ends belong to an event, so one shared moment is a clash. The test `touch-at-one-moment` has exactly one.

<figure data-figure="touching"></figure>

### Why the minutes matter

It is tempting to drop the minutes and compare only the hours. The test `hours-only-trap` shows what is lost.

<figure data-figure="hours-only"></figure>

### Cost

There are four times to turn into counts and two comparisons to make, whatever the events are. That is O(1) time. The code keeps four counts and two answers, so it is O(1) space. The slow way is O(1) too, since a day never gets longer, but it takes up to 1,440 steps where two comparisons will do.

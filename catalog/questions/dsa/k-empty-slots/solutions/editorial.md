## Check each day's new lamp

Two lit lamps with the right gap are easy to spot. The hard part is the lamps between them: one that lit too early spoils the pair.

A pair can only start to work on the day its second lamp lights. So follow the schedule, one day at a time. Only two lamps can pair with today's: the one `k + 1` places to its left, and the one `k + 1` places to its right. If one of those is lit, look at the lamps between. If all are dark, today is the answer.

The picture below runs this on the fourth example, with `k = 3`. Watch day 4: lamps 1 and 5 have the right gap, but lamp 2 is already lit.

<figure data-figure="each-day"></figure>

It is correct, because the days are checked in order and no pair is skipped. Checking only the two ends is the usual mistake. On `bulbs = [1, 2, 3]` with `k = 1` that returns 3, but lamp 2 is lit by then, so the answer is -1.

The cost is in looking between. With 100,000 lamps and `k = 50,000`, there are about 50,000 pairs, and each may need up to 50,000 looks. That is O(n × k) time and O(n) space. Neighbouring pairs look at almost the same lamps.

## Slide a window of days

Look at the grid again, one column at a time. Each lamp's column starts on the day it lights. That day is all we need to know about a lamp, so turn the schedule round: store `day[p]`, the day lamp `p` lights.

Now a pair needs no replay. Both ends are lit from the later of their two days. **The pair works if every lamp between lights after that day.** So only one of those lamps matters: the first to light.

The picture below shows this. The line is the day both ends are lit. Every blue column must rise above it.

<figure data-figure="pairs"></figure>

We go through the pairs by place, not by day. So when a pair works we can't stop: a later pair may give a smaller day. Keep the smallest.

### Find the first to light without searching

From one pair to the next, one lamp joins the group between the ends and one leaves. This moving group is a sliding window, and we want its smallest day.

Say a new lamp joins and lights before one already there. The older one will also leave the window sooner. So it can never again be the first to light, and we drop it.

The lamps still waiting then have rising days, front to back. The front is always the first to light. We drop from the back and let the front go, so we keep them in a deque, a list open at both ends. One kept in order like this is a monotonic deque.

Watch lamp 5 in the picture below. It waits behind lamp 3, takes over when lamp 3 becomes the left end, then leaves the same way.

<figure data-figure="deque"></figure>

### Why nothing is missed

A lamp stops waiting for one of two reasons. It is no longer between the ends, or a lamp that lights sooner will outlast it. Neither can be the first to light in any later window, so the front is always right.

Compare with the later end, not the earlier one. On `bulbs = [1, 3, 2]` with `k = 1`, the ends light on days 1 and 2. Using the earlier day returns 1, but the answer is 2.

With `k = 0` there is no lamp between, so nothing can spoil the pair. The code uses day `n + 1`, later than every real day.

### Cost

Turning the schedule round takes one pass. Then each lamp joins the deque once and leaves at most once, however wide the gap. That is O(n) time, and O(n) space for the days.

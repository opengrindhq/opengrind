## Count the trains at each arrival

Trains come and go all day, and it is hard to see how they should share platforms. It is easier to look at one moment. Every train at the station then needs its own platform.

So the answer is at least the largest number of trains there at once. It is also enough. Give each arriving train any free platform, and use a new one only when every other is taken. That happens only when all those trains are there together.

We can't check every moment, but we don't have to. Between arrivals, trains only leave, so the count can only fall. The largest count is always reached when some train arrives.

For each arrival time `t`, count the trains that arrived at or before `t` and leave at or after `t`. The picture below runs this on the fourth example. Count the lines that touch the marked time.

<figure data-figure="each-arrival"></figure>

This is correct, but every arrival looks at every train. That is O(n²) time and O(1) space. With 100,000 trains it means 10 billion checks, which is too slow.

## Sort both lists and sweep

Each count starts again from zero, although little has changed since the arrival before it. We would rather keep one count and update it.

An arrival puts one more platform in use. A departure frees one, and it makes no difference whose train left. So the arrivals and the departures can be pulled apart. The picture below shows the same trains, then only their times.

<figure data-figure="pulled-apart"></figure>

Sort the two lists separately and walk them together. Always take the earlier of the next arrival and the next departure. Add one for an arrival, take one away for a departure, and remember the highest count. Walking along a line of events like this is called a sweep. The two positions, `i` and `j`, are two pointers.

The picture below runs it. Watch the step at 1000, where an arrival and a departure fall together.

<figure data-figure="walk"></figure>

The walk stops after the last arrival. The departures still waiting can only lower the count.

### When an arrival and a departure fall together

A train still holds its platform in the minute it leaves. So at a shared time both trains are there, and the arrival must be counted first. In the code, that is why an arrival is taken when `arrives <= leaves`, and not only when it is smaller.

The picture below takes the departure first, on trains from 900 to 1000 and from 1000 to 1100. Watch the count at 1000.

<figure data-figure="tie"></figure>

It returns 1, but the two trains need 2 platforms.

### Cost

Sorting takes O(n log n) time. The walk takes each time at most once, so it adds only O(n). The two sorted copies take O(n) space.

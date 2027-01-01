## Walk one stay, day by day

A day is shared when both people are in the city. But the dates are text, and a stay can run across several months. It is hard to count days while each month has its own length.

So first give each date one number: its place in the year. January 1 is day 1, and December 31 is day 365. To find the number, add up the whole months that are over, then add the day of the month.

The picture below does this for the four dates of the first example.

<figure data-figure="day-numbers"></figure>

Now the month borders are gone. Alice's stay is a run of numbers, and so is Bob's. Visit each of Alice's days and ask if Bob is there too.

<figure data-figure="walk"></figure>

This is correct. A shared day must be one of Alice's days, and we check all of them.

The time is O(d), where d is the number of days in Alice's stay. That is at most 365, so it is fast enough here. The space is O(1). Still, look at the green days: they sit side by side. We found them one at a time, but we only need to know where they start and end.

## Number the days of the year and take the overlap

Both people must have arrived, so sharing can only start on the later arrival. It stops when either one leaves, so the last shared day is the earlier departure. Every day between those two is in both stays.

With day numbers, "later" is the larger number and "earlier" is the smaller one:

- `first` is the larger of the two arrivals.
- `last` is the smaller of the two departures.
- The number of days is `last - first + 1`.

In the picture below, watch the bottom line. Two comparisons cross out every day that can't be shared.

<figure data-figure="two-ends"></figure>

### Why add one

The subtraction counts the moves between days, not the days. From day 64 to day 68 there are four moves but five days. Leave out the `+ 1`, and the test `same-day-only` gives 0. Alice is there on July 4 only, and so is Bob, so the answer is 1.

### When they never meet

If one person leaves before the other arrives, `last` is smaller than `first`. The picture below shows what the sum does then.

<figure data-figure="apart"></figure>

So return the larger of the sum and 0. The third example hides this trap. Alice leaves on day 59 and Bob arrives on day 60, so the sum is already 0. It goes below 0 only when at least one day lies between the stays.

### Cost

There are always four dates. Each one adds up at most eleven months, and then two comparisons and one subtraction finish the work. The time is O(1), however long the stays are. Only a few numbers and the fixed list of month lengths are stored, so the space is O(1).

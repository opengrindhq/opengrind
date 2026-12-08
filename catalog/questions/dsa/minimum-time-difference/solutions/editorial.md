## Compare every pair of times

Turn each `HH:MM` into a count of minutes since midnight. For every pair of times, find the gap between them. The gap can be counted both ways round the clock, so take the smaller of the two: `d` and `1440 - d`. Keep the smallest gap found.

This is correct. It is quadratic in the number of times: for 20,000 times it looks at about 200 million pairs in the worst case. The time is O(n²), and the space is O(n) for the minutes.

## Sort the minutes, then compare neighbours

Sort the minutes. The closest two times are always next to each other in that order, so compare each neighbouring pair. The only pair not next to each other is the last time and the first time, and the gap across midnight is `first + 1440 - last`. Take the smallest of all these. Sorting costs O(n log n).

## Mark each minute of the day

A day has 1440 minutes. Keep 1440 flags. For each time, if its flag is already set, two times match, and the answer is 0. Otherwise set the flag.

With no repeats, the marked minutes are already in order when you walk the flags from 0 to 1439. Compare each marked minute with the next, and the last one with the first plus 1440. Each flag is looked at a fixed number of times, so the time is linear in the number of times, and the space is the fixed 1440 flags.

Walk through the example `11:00, 11:20, 09:15`. The minutes are 660, 680 and 555. Marking them gives 555, 660 and 680 in order. The gaps are 105 and 20, and the wrap is `555 + 1440 - 680 = 1315`. The smallest is 20.

You travel to an office by taking `n` rides, one after another in the given order. Ride `i` covers `dist[i]` kilometres.

You choose one speed for the whole trip, a whole number of kilometres per hour from 1 to 10^7. Every ride runs at that speed.

The first train leaves at hour 0, and trains leave only at whole hours. If a ride ends between two whole hours, you wait for the next whole hour before the following ride. You arrive when the last ride ends, with no wait after it.

<figure data-figure="question"></figure>

You have `hour` hours in total, and arriving exactly at `hour` is on time. Return the smallest speed that gets you there on time, or -1 if no speed from 1 to 10^7 does.

## Constraints

- `n == dist.length`
- `1 <= n <= 10^5`
- `1 <= dist[i] <= 10^5`
- `1 <= hour <= 10^9`
- `hour` has at most two decimal places.

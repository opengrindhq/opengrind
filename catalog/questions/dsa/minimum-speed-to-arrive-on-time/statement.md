You must get to an office by taking `n` rides, one after another in the given order. Ride `i` covers `dist[i]` kilometres.

The first ride leaves at hour 0. You choose one speed in kilometres per hour, and every ride runs at that speed. The speed must be a whole number from 1 to 10^7.

A train can only leave at a whole hour. If a ride ends between two whole hours, you wait for the next whole hour before the following ride leaves. The last ride needs no wait after it: you arrive when it ends.

You have `hour` hours in total, and arriving exactly at hour `hour` is on time. Return the smallest speed that gets you to the office within `hour` hours, or -1 if no speed from 1 to 10^7 does. The value of `hour` may carry up to two decimal places.

## Constraints

- `n == dist.length`
- `1 <= n <= 10^5`
- `1 <= dist[i] <= 10^5`
- `1 <= hour <= 10^9`
- `hour` carries no more than two decimal places.

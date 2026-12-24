Trains reach a station on the same day. Train `i` arrives at time `arrival[i]` and leaves at time `departure[i]`. The trains come in any order, and several may share a time.

A time is a number, hours then minutes on a 24-hour clock: `900` is 9:00 and `1430` is 14:30. Times are only compared by value, so a test may use any number from 0 to 2359.

<figure data-figure="question"></figure>

A train holds one platform from its arrival until its departure, both minutes included. A platform holds one train at a time. So if one train leaves at the minute another arrives, they need two platforms.

Return the fewest platforms that let every train arrive and leave without waiting.

## Constraints

- `1 <= arrival.length = departure.length <= 10^5`
- `0 <= arrival[i] <= departure[i] <= 2359`

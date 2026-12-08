Trains reach a station on the same day. Train `i` arrives at time `arrival[i]` and leaves at time `departure[i]`. A time is written as hours then minutes on a 24-hour clock with no colon, so `900` and `0900` are the same time. Compare times by their value.

A train holds a platform from its arrival until its departure. Two trains that are at the station at the same time need two different platforms. A platform can't be reused in the same minute: if one train leaves at the moment another arrives, they still need two platforms.

Return the fewest platforms that let every train arrive and leave without waiting.

## Constraints

- `1 <= arrival.length = departure.length <= 10^5`
- `0 <= arrival[i] <= departure[i] <= 2359`

A train runs along a line of `n` stations, numbered from 1 to `n`. It starts at station 1 at minute 0.

It goes from station 1 up to station `n`, then back down to station 1. That is one loop, and it repeats forever. The train stops at every station on the way out and again on the way back. So stations `n` and 1 each get two stops in a row where it turns round.

You are given `dwell`, a list of `n` waiting times. At each stop at station `i`, the train waits `dwell[i - 1]` minutes. Moving between stations takes no time. A stop that begins at minute `s` and lasts `d` minutes covers the minutes from `s` to `s + d - 1`, and the next stop begins at minute `s + d`.

<figure data-figure="question"></figure>

You are also given a list of minutes, `queries`, in any order and possibly with repeats. For each one, find the station the train is at during that minute.

Return the station numbers in the same order as `queries`.

## Constraints

- `1 <= dwell.length <= 10^5`
- `1 <= dwell[i] <= 10^4`
- `1 <= queries.length <= 10^5`
- `0 <= queries[i] <= 10^9`

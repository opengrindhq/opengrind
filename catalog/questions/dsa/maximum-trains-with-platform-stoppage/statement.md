A station has platforms numbered 1 to `platforms`. Each train is assigned to one platform, and it can only be given a stoppage there. A train occupies its platform from its arrival time until its departure time.

A platform can stop only one train at a time. It can take a train that arrives at the same minute the previous train departs.

Times are written as HHMM numbers, so 1015 means 10:15. Comparing the numbers compares the times.

Given the trains, return the largest number of trains that can each be given a stoppage at their own platform.

## Constraints

- `1 <= platforms <= 3000`
- `1 <= trains.length <= 3000`
- Each row of `trains` is `[arrival, departure, platform]`.
- `0 <= arrival < departure <= 2359`, and the last two digits of each time are at most 59.
- `1 <= platform <= platforms`

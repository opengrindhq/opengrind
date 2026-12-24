You are given a valid time, `time`, on a 24-hour clock, written as `HH:MM`.

<figure data-figure="question"></figure>

Write a new valid time using only the digits of the given one. A digit may be used any number of times, and not every digit has to be used. The new time must also be written as `HH:MM`, with leading zeros where needed.

Return the time the clock reaches first after the given time. After `23:59` the clock goes on from `00:00`, so the answer may be on the next day. If the only time you can write is the given one, return it.

## Constraints

- `time` is exactly five characters long, in the form `HH:MM`.
- `time` is a valid time: `0 <= HH < 24` and `0 <= MM < 60`.

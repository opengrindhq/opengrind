A clock time is written as `HH:MM`, with two digits for the hour and two digits for the minute. You are given a valid time.

Build a new time from the digits of the given one. Each digit may be used as many times as you like. Return the closest time that comes after the given time when you move forward through the day. The clock wraps past midnight, so after `23:59` comes `00:00`. If the only time you can build is the given time, return that time.

## Constraints

- `time` is exactly five characters long, in the form `HH:MM`.
- `time` is a valid time: `0 <= HH < 24` and `0 <= MM < 60`.

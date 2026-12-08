Clock times are written as `HH:MM` on a 24-hour clock, running from `00:00` to `23:59`. You are given two such times, `current` and `correct`, where `current` is not later than `correct`.

In one operation you may move `current` forward by 1, 5, 15 or 60 minutes. You may do this as many times as you like, and each move counts as one operation.

Return the fewest operations that turn `current` into `correct`.

## Constraints

- `current` and `correct` are both in the form `HH:MM`, with `00 <= HH <= 23` and `00 <= MM <= 59`.
- `current` is not later than `correct`.

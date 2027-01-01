You are given two times of day, `current` and `correct`, as text in the form `HH:MM` on a 24-hour clock. `current` is never later than `correct`.

One operation moves `current` forward by 1, 5, 15 or 60 minutes. You may use each size as many times as you like.

<figure data-figure="question"></figure>

Return the fewest operations that turn `current` into `correct`. If the two times are already the same, return `0`.

## Constraints

- `current` and `correct` are in the form `HH:MM`, from `00:00` to `23:59`.
- `current` is not later than `correct`.

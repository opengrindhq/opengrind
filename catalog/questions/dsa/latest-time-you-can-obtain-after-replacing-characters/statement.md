You are given a clock time `s` in 12-hour form, written as `HH:MM`. Some of its digits may have been replaced with a `?`. The colon is always in the middle and is never replaced.

Replace every `?` with a digit so that the result is a valid 12-hour time, from `00:00` through `11:59`, and as late as possible.

Return the resulting string. The picture below shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `s.length == 5`
- `s[2]` is the character `:`.
- Every other character is a digit or `?`.
- At least one valid time from `00:00` through `11:59` can be made from `s`.

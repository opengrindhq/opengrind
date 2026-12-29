You have `N` works. Work `i` can be done on one of two days: day `day2[i]` or day `day1[i]`, where `day2[i] < day1[i]`.

Give every work one of its two days. Then line the works up by `day1`, smallest first. Works with the same `day1` may go in any order you like. Read in that order, the days you gave must never go backwards: each day must be at least the one before it. Two works may fall on the same day.

Return the fewest days needed to finish all the work. Days are counted from 1, so this is the smallest possible value of the largest day you use.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N <= 10^5`
- `1 <= day2[i] < day1[i] <= 10^9`
- `day1` and `day2` both have length `N`.
- The works can come in any order.

A bank writes down how many guards work each day. `security[i]` is the number of guards on day `i`, counting days from 0. You are also given an integer `time`.

Day `i` is a good day to rob the bank when all three of these hold:

- At least `time` days come before it, and at least `time` days come after it.
- Over the `time` days before it and day `i` itself, the number of guards never goes up from one day to the next: `security[i - time] >= ... >= security[i]`.
- Over day `i` and the `time` days after it, the number of guards never goes down: `security[i] <= ... <= security[i + time]`.

Two days with the same number of guards are fine on either side.

<figure data-figure="question"></figure>

Return the indices of all the good days, in any order. If there are none, return an empty list. When `time` is 0, every day is good.

## Constraints

- `1 <= security.length <= 10^5`
- `0 <= security[i] <= 10^5`
- `0 <= time <= 10^5`

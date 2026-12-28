You get `nums`, a list of positive integers. A stretch is one or more neighboring values, taken in order. The whole list is a stretch too.

A stretch is complete when it holds as many different values as the whole list does. Repeats don't add to that number: `[2, 4, 2]` holds two different values.

<figure data-figure="question"></figure>

Return how many complete stretches there are. Count by position: two stretches that begin or end at different places count as two, even when their values match.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 2000`

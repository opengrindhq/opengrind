A die has `k` faces, numbered from 1 to `k`. It was rolled one or more times, and `rolls[i]` is the face it showed on roll `i`.

A **sequence** is a list of faces, each from 1 to `k`. A face may repeat. A sequence can be **taken** from `rolls` if its faces appear in `rolls` in the same order. They don't need to be next to each other.

Return the length of the shortest sequence that cannot be taken from `rolls`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rolls.length <= 10^5`
- `1 <= k <= 10^5`
- `1 <= rolls[i] <= k`

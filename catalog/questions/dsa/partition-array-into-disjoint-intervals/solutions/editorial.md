## Check each cut

Try every left length k from 1 up. For each, take the largest value among the first k and the smallest value among the rest. The first k where the left largest is no bigger than the right smallest is the answer. Each check reads the whole array, so the time is O(n²) in the worst case, and the space is O(1). With 100,000 values and an answer near the end, this is too slow.

## One pass with a running maximum

Walk the array once and keep two numbers: `running_max`, the largest value seen so far, and `left_max`, the largest value in the current left part. Start with the first value on both.

At each new value, there are two cases:

- If it is at least `left_max`, it can stay on the right. Update `running_max` if it is larger.
- If it is smaller than `left_max`, it must join the left part, or the cut would break. Move the cut to just after it. Every value up to here is now on the left, so the new `left_max` is the largest value seen so far, which is `running_max`.

The answer is the cut position plus one. Equal values need no special care: a value equal to `left_max` stays on the right, and the cut still works.

Walkthrough on example 1: `nums = [4, 2, 7, 1, 9, 8]`.

| Value | Compare with left max | Action | left max | running max | cut after |
|---|---|---|---|---|---|
| 4 (start) | | | 4 | 4 | 1st value |
| 2 | 2 < 4 | move cut | 4 | 4 | 2nd value |
| 7 | 7 ≥ 4 | stays right | 4 | 7 | 2nd value |
| 1 | 1 < 4 | move cut | 7 | 7 | 4th value |
| 9 | 9 ≥ 7 | stays right | 7 | 9 | 4th value |
| 8 | 8 ≥ 7 | stays right | 7 | 9 | 4th value |

The cut ends after the fourth value, so the answer is 4.

Each value is read once, so the time is O(n) and the space is O(1).

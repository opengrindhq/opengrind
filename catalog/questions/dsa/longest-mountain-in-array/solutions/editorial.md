## Walk up and down from every start

Start at each position in turn. Climb as far as the array rises, then fall as far as it falls. If the walk both climbed and fell, the positions from the start to the end form a mountain, and its length is the end minus the start, plus one. Keep the longest.

This is correct, because every mountain starts at some position and the walk from that position covers it exactly. But a long climb is walked again from every position on it. For a long rise and fall that is O(n²) time, O(1) space. At 10,000 values the limits are small enough that this brute force is acceptable, so they alone don't rule it out; the linear pass is the answer to aim for.

## One pass with up and down counts

Walk left to right and keep two numbers for the piece you are in: `up`, the steps climbed, and `down`, the steps fallen since the climb ended.

- A step up adds to `up`. If `down` was already above zero, the old mountain is over, so both counts restart first.
- A step down adds to `down`, but only while `up` is above zero. Then the piece has length `up + down + 1`, so record it.
- A flat step clears both counts.

On `[0, 1, 0, 0, 2, 3, 1, 0]`:

| Step to | Value | Action | up | down | Best |
|---|---|---|---|---|---|
| 1 | 1 | climb | 1 | 0 | 0 |
| 2 | 0 | fall, length 1 + 1 + 1 | 1 | 1 | 3 |
| 3 | 0 | flat, reset | 0 | 0 | 3 |
| 4 | 2 | climb | 1 | 0 | 3 |
| 5 | 3 | climb | 2 | 0 | 3 |
| 6 | 1 | fall, length 2 + 1 + 1 | 2 | 1 | 4 |
| 7 | 0 | fall, length 2 + 2 + 1 | 2 | 2 | 5 |

The answer is 5. The walk looks at each value once: O(n) time, O(1) space.

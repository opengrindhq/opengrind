## Try every width

Go through the widths from 1 up to the area. For each width that divides the area evenly, and is no larger than the length it gives, record the pair. The last pair recorded is the closest one, because larger valid widths sit closer to the middle.

This is correct. It costs one step for every number up to the area, so O(area) time and O(1) space. With the limit at ten million, that is up to about ten million steps. It is correct and the limits allow it, but the next approach does far less work.

## Step the width down from the root

The width is the smaller side, so it can never be larger than the square root of the area. Start the width at the whole part of that root, then step down until the width divides the area. The first one that divides is the closest pair, because the widths above it either fail to divide or give a length that is further from the width.

The loop runs from the root down to the nearest divisor. In the worst case, a prime area, it takes about the square root of the area in steps: O(√area) time and O(1) space.

Walk-through with `area = 60`:

| Width | Divides 60? | Length | Action |
|---|---|---|---|
| 7 | no (60 ÷ 7 leaves 4) | | step down |
| 6 | yes | 10 | stop |

The answer is `[10, 6]`.

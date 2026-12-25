You get a list of integers, `nums`. Remove as few values as you can, so that the values left form a mountain. Return how many you removed.

A mountain has at least three values. They climb to one top value, then fall:

- Before the top, each value is strictly smaller than the next one.
- After the top, each value is strictly smaller than the one before it.
- The top has at least one value on each side of it.

The values left keep their original order. Values can repeat in `nums`, but two equal values can't both stay on the same side of the top, and no kept value can equal the top.

The input always allows a mountain to be left.

<figure data-figure="question"></figure>

## Constraints

- `3 <= nums.length <= 1000`
- `1 <= nums[i] <= 10^9`

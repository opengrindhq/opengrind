A mountain is a list of at least three values that climbs strictly to one top value and then falls strictly. Every value before the top is smaller than the value after it, and every value after the top is smaller than the value before it. Equal neighbours break a slope, so they can't both be kept on the same side. The top is never the first or the last value.

Given `nums`, remove as few values as you can so that the values left, in their original order, form a mountain. Return how many values you removed.

The input always allows a mountain to be left.

## Constraints

- `3 <= nums.length <= 1000`
- `1 <= nums[i] <= 10^9`

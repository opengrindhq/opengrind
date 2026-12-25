You are given a list of non-negative integers `nums` and two bounds, `left` and `right`. A piece is one or more neighbouring entries of `nums`.

A piece counts when its largest value is at least `left` and at most `right`. Its other values may be below `left`.

<figure data-figure="question"></figure>

Return how many pieces count, or 0 when none do. Pieces at different positions are counted separately, even when they hold the same values. The answer always fits in a 32-bit integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `0 <= left <= right <= 10^9`

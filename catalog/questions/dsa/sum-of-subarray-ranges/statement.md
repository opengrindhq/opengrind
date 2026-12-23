You are given a list of integers, `nums`. Values can repeat and can be negative.

A piece is one or more neighbouring values of the list. Its gap is its largest value minus its smallest value, so a piece of one value has a gap of 0.

<figure data-figure="question"></figure>

Return the sum of the gaps of all the pieces of `nums`. Two pieces at different positions both count, even when they hold the same values.

## Constraints

- `1 <= nums.length <= 1000`
- `-10^9 <= nums[i] <= 10^9`

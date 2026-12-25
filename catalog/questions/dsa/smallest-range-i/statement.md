You are given a list of integers `nums` and an integer `k`. You may change each value once, by adding any integer from `-k` to `k`. Adding 0 leaves the value as it is, and a changed value may be negative.

The spread of a list is its largest value minus its smallest value.

Return the smallest spread the list can have after your changes.

<figure data-figure="question"></figure>

The list is never empty, and values can repeat. A list of one value has a spread of 0.

## Constraints

- `1 <= nums.length <= 10^4`
- `0 <= nums[i] <= 10^4`
- `0 <= k <= 10^4`

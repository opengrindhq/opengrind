Split the integers in `nums` into `k` groups of the same size. Every value goes into exactly one group, and no group may hold two equal values.

The incompatibility of a group is its largest value minus its smallest. A group of one value has incompatibility 0.

<figure data-figure="question"></figure>

Return the smallest possible sum of the groups' incompatibilities. If no split obeys the rules, return `-1`.

## Constraints

- `1 <= k <= nums.length <= 16`
- `nums.length` is divisible by `k`
- `1 <= nums[i] <= 16`

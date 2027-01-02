You are given two counts, `m` and `k`, and a list of numbers `nums`. Build every ordered list of `m` picks, where each pick is a position in `nums`. Positions start at 0. A position may be picked more than once, and the order of the picks matters.

A pick of position `i` adds `2^i` to the list's sum. The list counts when its sum has exactly `k` ones in binary. The weight of a list that counts is the product of the values at its picked positions, repeats included.

<figure data-figure="question"></figure>

Return the total weight of all the lists that count, modulo `1000000007`. If no list counts, return 0.

## Constraints

- `1 <= m <= 20`
- `1 <= nums.length <= 30`
- `1 <= k <= 40`
- `0 <= nums[i] <= 10^9`

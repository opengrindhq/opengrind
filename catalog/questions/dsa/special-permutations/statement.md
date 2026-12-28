You are given a list `nums` of positive integers, all different.

An ordering puts all the numbers in a row, each used once. It is special when, for every two neighbours, one is a multiple of the other. Either of the two may come first.

<figure data-figure="question"></figure>

Return how many special orderings there are. The count can be very large, so return the remainder after dividing it by `10^9 + 7`.

## Constraints

- `2 <= nums.length <= 14`
- `1 <= nums[i] <= 10^9`
- All values in `nums` are different.

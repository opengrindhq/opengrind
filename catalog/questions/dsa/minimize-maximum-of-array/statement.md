You have an array `nums` of integers, each zero or more. In one move, pick a position `i` after the first (`i > 0`) where `nums[i]` is above zero. Take 1 away from `nums[i]` and add 1 to `nums[i - 1]`.

You may make any number of moves, or none. Your aim is to make the largest value in the array as small as you can. Return that largest value.

The picture shows the second example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`

You have a list `nums` of integers. It has at most 50 different values, and each value may appear many times.

There are `m` customers. Customer `i` orders exactly `quantity[i]` copies of one value: all the items handed to that customer must be the same. Two customers may get copies of the same value, as long as the copies handed out never add up to more than the number of times that value appears in `nums`. Items nobody needs can stay unused.

Return `true` if every customer can be served this way, and `false` otherwise.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 1000`
- `nums` has at most 50 different values
- `1 <= quantity.length <= 10`
- `1 <= quantity[i] <= 10^5`

You have a list `nums` of integers, the items to give out. The same value may appear many times.

There are `m` customers. Customer `i` wants exactly `quantity[i]` items, and all of them must have the same value.

Two customers may be given the same value. Together they can't get more copies of it than `nums` holds. Items left over stay unused.

<figure data-figure="question"></figure>

Return `true` if every customer can get what they want, and `false` otherwise.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 1000`
- `nums` has at most 50 different values
- `m == quantity.length`
- `1 <= m <= 10`
- `1 <= quantity[i] <= 10^5`

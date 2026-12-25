You get a list of integers `nums`, with positions counted from 0. Values may repeat.

Each position `i` splits the list into two parts:

- The left part is every number from position 0 up to and including `i`.
- The right part is every number after `i`. At the last position it is empty.

<figure data-figure="question"></figure>

The average of a part is its sum divided by how many numbers it has, rounded down. The average of an empty part is 0.

The difference at `i` is the absolute difference between the two averages.

Return the position with the smallest difference. If several positions tie, return the lowest one.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^5`

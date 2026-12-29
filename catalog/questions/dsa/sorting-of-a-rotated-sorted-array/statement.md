A list of integers in increasing order was shifted to the right some number of places. Each value that went past the end came back in at the front. You are given the list after the shift.

Return its values in increasing order, as a new list.

<figure data-figure="question"></figure>

- The shift can be zero, so `nums` may already be in order.
- Values may repeat. Keep every copy.
- You are not told how far the list was shifted.

## Constraints

- `1 <= nums.length <= 10^4`
- `-10^9 <= nums[i] <= 10^9`

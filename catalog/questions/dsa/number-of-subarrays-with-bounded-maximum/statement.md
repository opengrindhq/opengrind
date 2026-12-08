Given a list of non-negative whole numbers `nums` and two bounds, `left` and `right`, count the pieces of `nums` that are contiguous, non-empty, and whose largest value is at least `left` and at most `right`.

A piece is a run of neighbouring entries, so a piece can hold entries that are outside the bounds, as long as its largest value is inside them.

Return the number of such pieces. The tests are built so that the count fits in a 32-bit integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `0 <= left <= right <= 10^9`

You get a list of integers `nums`, with positions counted from 0, and an integer `k`. An index `i` is good when all of these hold:

- There are at least `k` values on each side of it: `k <= i < nums.length - k`.
- The `k` values just before it never rise from one to the next.
- The `k` values just after it never fall from one to the next.

Two equal neighbors are fine on either side. The value at `i` itself doesn't matter.

Return every good index in increasing order. If there are none, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `3 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
- `1 <= k <= nums.length / 2`

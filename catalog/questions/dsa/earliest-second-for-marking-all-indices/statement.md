You are given `nums`, a list of `n` integers, and `change_indices`, a list of `m` positions. Positions count from 1, so position `p` is the `p`-th value of `nums`. At the start, every position is unmarked.

Seconds count from 1 to `m`, and second `s` lists one position: the `s`-th entry of `change_indices`. In each second you may do one of these, or nothing:

- Pick any position and subtract 1 from its value.
- Mark the position this second lists, if its value is exactly 0.

<figure data-figure="question"></figure>

Return the earliest second by which every position can be marked, or -1 if that can't be done in `m` seconds.

## Constraints

- `1 <= n <= 2000`
- `1 <= m <= 2000`
- `0 <= nums[i] <= 10^9`
- `1 <= change_indices[s] <= n`

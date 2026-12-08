You are given `nums`, a list of `n` integers, and `change_indices`, a list of `m` positions. Positions are numbered from 1, so position `p` is the `p`-th value of `nums`, and every entry of `change_indices` is a position between 1 and `n`.

At the start every position is unmarked, and the goal is to mark all of them. Seconds are numbered from 1 to `m`. In each second `s`, you may do exactly one of these:

- Choose any position and subtract 1 from its value in `nums`.
- Look at the position `change_indices[s]`. If its value in `nums` is 0, mark that position.
- Do nothing.

Return the earliest second in the range 1 to `m` by which every position can be marked when the actions are chosen well, or -1 if that is impossible.

## Constraints

- `1 <= n <= 2000`
- `1 <= m <= 2000`, where `m` is the length of `change_indices`
- `0 <= nums[i] <= 10^9`
- `1 <= change_indices[s] <= n`

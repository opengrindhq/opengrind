You are given `groups`, a list of integer lists, and an integer array `nums`. Indexes count from 0, and values may repeat.

Decide whether you can choose one piece of `nums` for every group so that:

- each piece is a run of neighbouring positions that holds exactly its group's values, in the same order,
- no position of `nums` is in more than one piece, and
- the pieces appear in `nums` in the same order as the groups.

Pieces may touch, and positions of `nums` may be left unused.

Return `true` if you can, and `false` otherwise.

<figure data-figure="question"></figure>

## Constraints

- `1 <= groups.length <= 10^3`
- `1 <= groups[i].length`, and the lengths of all groups add up to at most `10^3`
- `1 <= nums.length <= 10^3`
- `-10^7 <= groups[i][j], nums[k] <= 10^7`

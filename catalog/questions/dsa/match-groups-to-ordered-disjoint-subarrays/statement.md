You are given a list of groups. Each group is a list of integers. You are also given an integer array `nums`, indexed from 0.

Decide whether you can cut one contiguous piece out of `nums` for every group so that:

- each piece holds exactly the values of its group, in the same order,
- no position of `nums` is used by more than one piece, and
- the pieces appear in `nums` in the same order as the groups.

Return `true` if you can, and `false` otherwise.

## Constraints

- `1 <= groups.length <= 10^3`
- `1 <= groups[i].length`, and the lengths of all groups add up to at most `10^3`
- `1 <= nums.length <= 10^3`
- `-10^7 <= groups[i][j], nums[k] <= 10^7`

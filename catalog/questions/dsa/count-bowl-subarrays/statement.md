You are given an array `nums` of distinct integers. Picture each one as a wall: the larger the integer, the taller the wall.

A subarray is a run of walls next to each other. It is a **bowl** when:

- it has at least three walls, and
- its first wall and its last wall are both taller than every wall strictly between them.

The two end walls don't have to be the same height.

<figure data-figure="question"></figure>

Return the number of subarrays that are bowls. If there are none, return `0`.

## Constraints

- `2 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- All values in `nums` are distinct.

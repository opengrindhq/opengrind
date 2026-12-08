There are `n` tiles arranged in a ring, numbered from 0 to n - 1 going around. The last tile sits next to the first. Each tile is either red (0) or blue (1).

A group is any `k` tiles that sit next to each other on the ring, starting from some tile and going round. A group alternates when every pair of neighbouring tiles inside it has different colours. Only the k - 1 pairs that sit side by side within the group are compared; when k equals the number of tiles, the group's last tile and first tile are not compared with each other.

Return how many groups alternate. Two groups that start on different tiles count as different, even when they show the same colours.

## Constraints

- `3 <= colors.length <= 10^5`
- `colors[i]` is 0 or 1
- `3 <= k <= colors.length`

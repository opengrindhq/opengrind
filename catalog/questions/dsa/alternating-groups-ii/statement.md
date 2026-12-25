There are `n` tiles in a ring, numbered 0 to n - 1. The last tile sits next to the first. `colors[i]` is the colour of tile `i`: 0 is red and 1 is blue.

<figure data-figure="question"></figure>

A group is `k` tiles side by side, going round the ring from some starting tile. A group alternates when every two neighbouring tiles inside it have different colours. When `k` equals `n`, the group's last and first tiles also touch on the ring, but they are not compared.

Return how many groups alternate. Two groups with different starting tiles count separately, even when they show the same colours. If no group alternates, return 0.

## Constraints

- `3 <= colors.length <= 10^5`
- `colors[i]` is 0 or 1
- `3 <= k <= colors.length`

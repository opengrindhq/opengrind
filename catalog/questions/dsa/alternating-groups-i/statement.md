There are `n` tiles set in a ring, where `n` is `colors.length`. Tile `i` has the color `colors[i]`, which is 0 or 1. The ring closes up, so the last tile sits next to the first.

<figure data-figure="question"></figure>

Three tiles in a row form an alternating group when the middle tile has a different color from both tiles beside it. A group may wrap past the last tile and carry on at the first.

Every tile is the middle of exactly one group, so the ring has `n` groups to look at. Groups with different middle tiles count separately.

Return how many of the groups are alternating. If none is, return 0.

## Constraints

- `3 <= colors.length <= 100`
- `colors[i]` is 0 or 1

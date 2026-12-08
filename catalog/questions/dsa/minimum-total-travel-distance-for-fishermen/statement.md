There are `n` fishing spots in a row, numbered 1 through `n`. Three gates sit at the spots given by `gates`, and gate `i` has `fishermen[i]` fishermen waiting at it. Two gates may share a spot.

You open the three gates one at a time, each exactly once, in an order you choose. When a gate opens, its fishermen are placed one by one. Each person walks to the closest spot that is not yet claimed and claims it. Claimed spots stay claimed. If two unclaimed spots are equally close, the person takes the lower-numbered one. A fisherman's walk is the absolute difference between their gate's spot and the spot they claim. A gate's whole group must claim its spots before the next gate opens.

Return the least total walking across all people, using the best sequence.

## Constraints

- `1 <= n <= 100000`
- `gates` has exactly three values, each `1 <= gates[i] <= n`
- `fishermen` has exactly three values, each `0 <= fishermen[i]`
- The fishermen total at most `n`: `fishermen[0] + fishermen[1] + fishermen[2] <= n`
- The answer fits in a 64-bit integer.
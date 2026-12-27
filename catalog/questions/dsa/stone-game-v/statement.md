Some stones stand in a row. Stone `i` has the value `stone_value[i]`. Stones may have the same value.

Alice and Bob play in rounds. In each round:

1. Alice cuts the row into a left part and a right part. Each part has at least one stone.
2. Bob throws away the part with the larger total value. If the totals are equal, Alice chooses which part he throws away.
3. Alice scores the total of the part that is left. The next round is played with that part.

<figure data-figure="question"></figure>

The game ends when one stone is left. Alice's scores add up over the rounds. Return the highest total she can reach. If the row starts with one stone, that is `0`.

## Constraints

- `1 <= stone_value.length <= 500`
- `1 <= stone_value[i] <= 10^6`

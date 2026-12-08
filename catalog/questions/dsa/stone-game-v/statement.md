A row of stones sits in a line. Stone `i` has the value `stone_value[i]`.

The game runs in rounds. In each round, Alice cuts the current row into a non-empty left part and a non-empty right part. Bob adds up the stones in each part and throws away the part with the larger total. Alice scores the total of the part that is left. If the two totals are equal, Alice chooses which part Bob throws away. The next round starts with the part that is left.

The game ends when a single stone is left. Return the highest score Alice can reach.

## Constraints

- `1 <= stone_value.length <= 500`
- `1 <= stone_value[i] <= 10^6`

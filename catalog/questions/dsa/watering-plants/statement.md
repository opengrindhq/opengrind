A row of plants stands beside a river. Plant `0` is one step from the river, and each plant after it is one step further along. Plant `i` needs `plants[i]` units of water.

You start at the river with a full can that holds `capacity` units. Water the plants in order, from the first to the last. Each plant gets all the water it needs in one go.

<figure data-figure="question"></figure>

If the can holds less than the next plant needs, walk back to the river, fill the can to the top, and walk out to that plant. If it holds enough, even exactly enough, walk straight on. You can't refill at any other time.

Return the total number of steps you walk to water every plant. The walk ends at the last plant, so there is no trip back to the river after it.

## Constraints

- `1 <= plants.length <= 1000`
- `1 <= plants[i] <= 10^6`
- `max(plants) <= capacity <= 10^9`

A row of plants stands beside a river. The first plant is one step from the river, and each plant after it is one step further along. Plant `i` needs `plants[i]` units of water.

You start at the river with a can that holds `capacity` units, full. You walk along the row one step at a time and water the plants in order, from the first to the last. Each plant gets all of the water it needs in one go. If the can holds less water than the next plant needs, you must walk back to the river and fill the can to its full capacity before you reach that plant. You cannot refill at any other time.

Return the total number of steps you walk to water every plant. You do not walk back to the river after the last plant.

## Constraints

- `1 <= plants.length <= 1000`
- `1 <= plants[i] <= 10^6`
- `max(plants) <= capacity <= 10^9`

Houses stand in a ring, and house `i` holds `nums[i]` money. Because they form a ring, the first house and the last house are neighbours.

You may take the money from any set of houses, but never from two neighbouring houses. You may skip any house, even several in a row.

<figure data-figure="question"></figure>

Return the most money you can take. A single house has no neighbour, so with one house you take its money.

## Constraints

- `1 <= nums.length <= 100`
- `0 <= nums[i] <= 1000`
- Houses may hold the same amount of money.

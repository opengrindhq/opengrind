One-way routes connect pairs of cities. Route `i` goes from city `routes[i][0]` to city `routes[i][1]`. Cities are numbered from 0 to `cities - 1`.

A plan starts at city `start` and ends at city `goal`. It follows routes one after another, so each route begins where the one before it ended. A plan may never visit the same city twice.

<figure data-figure="question"></figure>

Return the largest number of cities a plan can visit, counting both the start and the goal. If no plan reaches the goal, return 0.

## Constraints

- `2 <= cities <= 10`
- `1 <= routes.length <= 90`
- each `routes[i]` is `[from, to]` with `0 <= from, to < cities` and `from != to`
- no route appears more than once
- `start != goal`, and both are between 0 and `cities - 1`

## Pattern

Keep the current answer up to date as the graph changes. Work out which parts of it a single change can touch, and push only those changes forward.

## Key insight

Every road in this problem goes to a higher-numbered city. So the cities can be settled in order, and a new road can only shorten the trips to the cities after its target. An improvement has to travel along every road that leaves a changed city, not only the new one.

## Questions that lead there

1. Before any road is added, how many steps does the trip from city 0 to the last city take?
2. A new road from `u` to `v` helps some cities. Which ones can change?
3. Does a shorter trip to `v` help the cities after `v`? How?
4. If the cities are visited in order, when is each city's distance final?
5. How long does one full pass over the cities and roads take, compared with recomputing every pair?
6. Does a new road ever make a trip longer?

## Traps

- **Updating only the target.** Ask: "After the shorter trip reaches the new road's target, how does the trip to the last city change?" Let them run `stacked-jumps`.
- **Assuming the original chain after the new road.** Ask: "Could an earlier road already skip part of that chain?" Let them run `stacked-jumps`.
- **Recomputing every pair.** Ask: "How many steps does that take at the largest limits?" Let them run `zero-fan-max`.

## Prerequisites

- Breadth-first and shortest-path ideas on unit-length roads.
- Dynamic programming over an ordered list.

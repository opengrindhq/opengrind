## Pattern

Look at every edge of a tree and add up what crosses it, working from the leaves toward the root.

## Key insight

Each road carries everyone from the cities below it. The cars needed for that road is the number of people below, divided by the seats and rounded up. The fuel is the sum of these over all roads.

## Questions that lead there

1. Pick one road. Who has to cross it on the way to the capital?
2. How many people can share one car, and what does that say about the cars for that road?
3. How does the count for a road relate to the counts of the roads directly below it?
4. In what order should the counts be filled in, so each one is complete before it is used?
5. What count does a city with no cities below it contribute?

## Traps

- **One car per representative.** Ask: "If a car seats two, how many cars cross a road that five people use?" Let them run `one-car-per-rep-trap`.
- **Rounding down.** Ask: "Four cities sit directly on the capital and each car seats three. How many cars does the road to each city need?" Let them run `floor-trap`.

## Prerequisites

- Trees and paths from a root.
- Breadth-first order, and handling each child before its parent.

## Pattern

Breadth-first search from one starting city, keeping the smallest length over every road it looks at.

## Key insight

A route may repeat roads. So it can go out to any road it can get to from city 1, cross it, come back, and then go on to city n. The best score is the shortest road that city 1 can get to.

## Questions that lead there

1. Show `question`. Pick any route from city 1 to city 7. What is its score?
2. Could you list every route and keep the lowest score? What does repeating roads do to that list?
3. Show `out-and-back` at its first stage. City 4 is a dead end. Can a route to city 7 still use its road?
4. Step through the rest of `out-and-back`. What did the trip to city 4 cost us, and what did it gain?
5. For which other roads does the same trip work? Is there a road where it doesn't?
6. So which roads do you need to look at, and what do you keep from them?
7. How would you visit each of those roads? Show `walk`, then step through it.
8. At city 7 the walk has found the end. Why doesn't it stop?
9. Why is the road between cities 5 and 6 crossed out at the end?

## Traps

- **Looking only at the roads at the two ends.** Ask: "Could the shortest road be in the middle of the map?" Let them run `shorter-in-the-middle`.
- **Following the route with the fewest roads.** Ask: "Would a longer way round cross a shorter road?" Let them run `direct-road-first`.
- **Stopping when the walk gets to city n.** Ask: "Which cities are still waiting at that moment?" Let them run `example-4`.
- **Taking the shortest road of the whole input.** Ask: "Can city 1 ever get to that road?" Let them run `cut-off-short-road`.

## Prerequisites

- Storing a graph as a list of neighbours for each node.
- Breadth-first or depth-first search, and the marks that stop it from going round a loop forever.

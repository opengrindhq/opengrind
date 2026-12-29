## Pattern

Minimum weight cycle: take out each edge in turn, and run Dijkstra's algorithm between its two ends.

## Key insight

A closed walk that repeats no road contains a cycle that is no heavier. Take any road out of a cycle, and what is left is a way back between its two ends. So the lightest cycle through a road is its weight plus its cheapest way back without it. Give every road a turn and keep the smallest total.

## Questions that lead there

1. Show `question`. Which round trips can you find, and what does each weigh?
2. Could we follow every route until it comes home? How many routes might there be?
3. A closed walk passes through one vertex twice. What could you leave out to make it lighter?
4. Show `one-road-out` up to the round. We take one road out of it. What do the other roads still do?
5. Step to the end. If we know one road is in our round, how should we choose the rest?
6. Why must the search leave that road out?
7. We don't know which roads are in the best round. What can we do? Show `every-road`, then step through it.
8. Stop at the dead end. What does it mean when there is no way back?
9. Several rows have the same total. Why?
10. How many searches are there, and what does each one cost?

## Traps

- **Leaving the road in the search.** Ask: "There is one road, from 0 to 1. What is the cheapest way back?" Let them run `two-cities`: this mistake returns 2000.
- **Taking the way back with the fewest roads.** Ask: "Is one heavy road always better than three light ones?" Let them run `hub-shortcuts`: this mistake returns 1001, not 4.
- **Keeping the costs from the last search.** Ask: "The second search begins. What does it already know?" Let them run `lone-triangle`: old costs make it return 2.
- **Returning 0 or infinity when there is no closed walk.** Ask what your best total holds if no road has a way back. Let them run `path-no-cycle`.
- **Stopping at the first round found.** Let them run `two-triangles`: the first round weighs 6, a later one 3.
- **Trying only the lightest road.** Ask: "Must the lightest road be part of a round?" Let them run `pendant-tail`, where it leads to a dead end.

## Prerequisites

- Dijkstra's algorithm with a heap.
- Neighbour lists for a graph.
- What a cycle is.

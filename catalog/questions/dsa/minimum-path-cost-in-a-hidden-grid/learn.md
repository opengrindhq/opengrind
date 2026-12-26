## Pattern

Map a hidden area with steps you can undo, then run Dijkstra's shortest path on the map.

## Key insight

Exploring is free and every step can be undone, so we can map every cell we can reach before choosing a route. On the map, take the waiting cell with the lowest cost. Every other way into it passes a waiting cell that costs at least as much, and each step adds at least 1. So its cost is final.

## Questions that lead there

1. Show `question`. You can see the costs here. What can your code find out from where it stands?
2. How do you learn what a cell costs? Does that step count toward the answer?
3. You stepped into a cell and none of its sides is new. How do you get to the cells you haven't tried?
4. Show `map`, then step through it. Before each step, ask which side it tries next.
5. Now you have a map. Which costs do you know at once? What can a cell offer its neighbours?
6. Show `sweeps`, then step through it. At sweep 2 the target has a cost. Can we stop?
7. Why is it safe to stop when a sweep lowers nothing?
8. The sweeps read the same cells again and again. Of all the waiting cells, whose cost can't drop any more? Why?
9. Show `cheapest-first`, then step through it. Before each step, ask which cell is taken.
10. When is the 9 taken, and why so late?

## Traps

- **Returning the first route found.** Ask: "Who chose that route, the costs or the order of your directions?" Let them run `down-first-trap`, then show the picture first-route and step through it.
- **Counting steps.** Ask: "Does the route with the fewest steps have the lowest cost?" Let them run `expensive-short-way`.
- **Stopping the sweeps when the target first gets a cost.** Ask: "Could a longer route still arrive with a lower one?" Let them run `expensive-short-way`.
- **Forgetting to step back.** Ask: "Where does the master think you are now?" Let them run `zero-walls`.
- **Paying for the start.** Ask: "Do you ever enter the cell you start on?" Let them run `one-step`.

## Prerequisites

- Depth-first search on a grid, with a stack.
- A min-heap: adding an item and taking the smallest both take O(log n) time.

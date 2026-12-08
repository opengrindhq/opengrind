## Pattern

Walk a graph one edge at a time, keep the current route, and report the route when the goal is reached.

## Key insight

The answer is not any route. It is the route the walk is standing on when it first reaches the target. Keep that route as a list of the vertices you are standing on, and the answer is that list read backwards. Each vertex is entered once and left once, so nothing is searched twice.

## Questions that lead there

1. If you could write down only one route, which one would it be at the moment you arrive at the target?
2. When you stand on a vertex with no unvisited neighbour, where do you go next?
3. How can you know which vertices you are standing on right now, without rebuilding the list each time?
4. What should happen to the route when you step back? How do you keep it correct?
5. The answer is read backwards. Which vertex does the returned list begin with, and which does it end with?

## Traps

- **Taking the shortest route.** Ask whether the walk ever looks for the fewest steps. Let them run `shortest-trap`.
- **Returning the route in walk order.** Ask which end of the route the answer starts from. Let them run `dead-end-first`.
- **Adding each edge one way.** Ask whether a road can be used from both ends. Let them run `reverse-edge`.
- **Never marking a vertex as visited.** Ask what a cycle does to the walk. Let them run `cycle-around`.
- **Mishandling start equal to target.** Ask what the route is when there is only one vertex. Let them run `same-end`.

## Prerequisites

- Adjacency lists for an undirected graph.
- Keeping state in a list while a loop runs, and reading it in reverse.

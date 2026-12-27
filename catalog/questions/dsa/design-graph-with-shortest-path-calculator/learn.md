## Pattern

Keep the graph as lists of outgoing edges, and run a shortest-path search, Dijkstra's algorithm, for every query.

## Key insight

Every edge costs more than 0. So the waiting node with the smallest cost can't be reached more cheaply through another waiting node, and its cost is final. And because a new edge can change any answer, only the edges are kept, never the answers.

## Questions that lead there

1. Show `question`. What is the cheapest way from 0 to 2, and how did you find it?
2. The same query may come twice. Could you keep the first answer? What would have to stay true?
3. Show `stale`, then step through it. At which step did the kept answer become wrong?
4. So what must the class keep, and what must it work out again?
5. Now take one query. You are at the start, and its edges give two nodes a first cost. Can either of those costs still fall?
6. One of them has the smallest cost of all the nodes that wait. How else could you get to it, and what would that cost?
7. Once a cost is final, what should you do with the edges that leave that node?
8. Show `settle`, then step through it. Why does node 3 get 12 first, and why don't we return it?
9. How does the search end for node 4?
10. Which edges does the search ask for at each step? How should the class store them, so that adding one is quick?
11. Show `fresh`, then step through it. What did the new edge change, and what did it leave alone?

## Traps

- **Keeping answers between queries.** Ask: "After you add an edge, could the same query have a new answer?" Let them run `stale-answer`.
- **Stopping when the target first gets a cost.** Ask what else could still lower it. Let them run `cheaper-detour`.
- **Counting edges instead of cost.** Ask whether the route with the fewest edges is always the cheapest. Let them run `cheaper-detour`.
- **Adding each edge in both directions.** Ask which node may use the edge. Let them run `one-way-street`.
- **Returning the "no route yet" value.** Ask what the query gives back when the target never gets a cost. Let them run `one-way-street`.

## Prerequisites

- A graph as a list of outgoing edges for each node.
- Finding the smallest item in a list with a scan.
- Writing a class that keeps its data between calls.

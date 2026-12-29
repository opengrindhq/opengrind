## Pattern

Dijkstra's algorithm run backwards from the target, where a route costs its heaviest edge instead of the sum of its edges.

## Key insight

Each node needs only one outgoing edge, the first edge of its best route to node 0. So the threshold, which is at least 1, never limits us. A node's best route is the one whose heaviest edge is lightest, and the answer is the largest of those numbers over all nodes.

## Questions that lead there

1. Show `question`. Which nodes can reach node 0, and by which routes?
2. With a threshold of 1, could each node just keep its lightest edge? Show `cheap-loop`, then step through it. What did the rule never ask?
3. Show the first stage of `routes`. If only the heaviest edge that remains counts, what does each route cost?
4. Show its best route. Why does the longest route win here?
5. Once node 3 gets to node 1, which way should it go on? So how many outgoing edges does each node need?
6. What does that say about the threshold? Show the last stage.
7. If you know the best number for every node, what is the answer to the whole question?
8. All routes end at node 0. How could one search find the numbers for all nodes at once?
9. Show `walk` and take the first step. Numbers 3, 8 and 20 are waiting. Which one can't get any lighter, and why?
10. An edge of weight 4 leads into node 2, whose number is 3. What number does it offer node 1?
11. Finish `walk`. What should happen to the old 8 and 20 when they come out?
12. What do you return if some node never gets a number?

## Traps

- **Cutting edges by the threshold first.** Ask: "Where does the lightest edge lead?" Let them run `cheap-loop-trap`.
- **Adding the weights along a route.** Ask which single edge decides how heavy a route is. Let them run `walk-down-chain`.
- **Keeping the first number written.** Ask whether a longer route could still be lighter. Let them run `detour-is-lighter`.
- **Searching forwards from node 0.** Ask which way each node has to travel. Let them run `one-edge`.
- **Forgetting nodes with no route.** Ask what number a node has if the search never meets it. Let them run `stuck-node`.

## Prerequisites

- Directed graphs, and a list of edges for each node.
- Min-heaps: how to take the smallest entry first, and what that costs.
- Dijkstra's algorithm helps, but the lesson can build it from the picture.

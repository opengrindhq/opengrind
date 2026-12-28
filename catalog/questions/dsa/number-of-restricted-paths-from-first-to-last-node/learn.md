## Pattern

Shortest distances first, with Dijkstra's algorithm run from the last node, then a count for each node, filled in from the nearest node to the farthest.

## Key insight

Every allowed step goes to a strictly nearer node. So a node's count is the sum of its nearer neighbours' counts, and going from nearest to farthest means those are always finished.

## Questions that lead there

1. Show `question`. To judge the step from 1 to 3, which two numbers do you need?
2. The input doesn't give those numbers. How many nodes need one, and where do all those distances end?
3. So where should the search for distances start? Show `distances` and take the first step.
4. Node 3 has distance 3 now. Could it still fall? Could node 4's? Step on and check.
5. Later the queue hands over 3 for node 3. What should happen to it?
6. With the distances known, which edge of this graph can no path ever use?
7. How would you count the paths with no cleverness at all? Show `every-path`, then step through it.
8. The path from 1 to 3 to 5 is not the lightest. Why does it count?
9. In the finished tree, which node is walked from twice? Does the second walk tell us anything new?
10. If you knew the count for every nearer neighbour of a node, what would the node's own count be?
11. In what order can you fill in the counts so nothing is missing when you need it? Show `counts`, then step through it.
12. Node 3 has 2 paths. How does node 1 use them without walking them?

## Traps

- **Measuring distance in edges.** Ask: "Is one heavy edge nearer than three light ones?" Let them run `hop-count-trap`.
- **Allowing a step to an equal distance.** Ask whether that step gets any nearer. Let them run `example-4`: node 3 adds node 2's count, and the answer comes out as 4.
- **Counting only the lightest paths.** Ask: "Does the rule say anything about the path's own weight?" Let them run `example-1`.
- **Leaving out the modulo.** Ask how many paths thirty layers of two nodes make. Let them run `layered-overflow`.
- **Measuring from the first node.** The rule is about the distance to the last node. Getting farther from the start is a different rule. Let them run `diamond-tie`.

## Prerequisites

- A graph stored as a list of neighbours for each node.
- A priority queue: putting an item in, and taking the smallest out.
- Dijkstra's algorithm helps, but the pictures build it from the start.

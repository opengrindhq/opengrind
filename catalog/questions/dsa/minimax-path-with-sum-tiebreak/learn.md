## Pattern

Two goals in strict order on one graph: settle the first goal with union-find, then run Dijkstra's algorithm for the second on the edges that are still allowed.

## Key insight

Find the smallest possible largest edge first. Once every heavier edge is taken out, all the paths that are left tie on the first goal, so only the total matters.

## Questions that lead there

1. Show `question`. Which of the three paths has the smallest total? Why doesn't it win?
2. The other two paths tie on the largest edge. What decides between them?
3. Suppose one search keeps the best pair for each node, largest edge first and then total. Show `one-pair` and step until node 3 is overwritten. Which pair would you rather have kept?
4. Step on to the end. Why did the lighter way into node 3 gain nothing?
5. What would you need to know at node 3 to choose well?
6. Forget the totals. If you add edges lightest first, when does the first path appear? Show `lightest-first`, then step through it.
7. Why can't any path have a smaller largest edge than the one that joined them?
8. Now take out every heavier edge. What do all the paths that are left have in common?
9. So what is the only thing left to compare? Show `smallest-total`, then step through it. What does node 3 keep this time?
10. How do you get the path itself, and not only its total?

## Traps

- **Taking the smallest total and reporting its largest edge.** Ask: "Could a path with a bigger total avoid the heaviest edge?" Let them run `sum-first-trap`.
- **Keeping one best pair for each node in a single search.** Ask what happens when a heavier edge comes later. Let them run `heavy-last-edge`, or `pair-label-trap`.
- **Using only the edges that joined two groups.** Ask: "Was the edge from 1 to 3 useless, or only not needed yet?" On `heavy-last-edge` this gives a total of 16.
- **Treating a bottleneck of zero as no path.** Ask what the lightest edge can weigh. Let them run `two-nodes-zero`.

## Prerequisites

- A graph stored as a list of neighbours for each node.
- Union-find: joining two groups, and asking whether two nodes are in the same one.
- Dijkstra's algorithm with a heap, and links back to rebuild the path.

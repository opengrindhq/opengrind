## Pattern

Dijkstra's algorithm on the original nodes, then arithmetic on each edge.

## Key insight

The only ways into a chain are its two ends. So once you know the fewest steps to each original node, the steps left at an edge's two ends say how many of its new nodes you reach. Add the two, and never count more than the chain holds.

## Questions that lead there

1. Show `question`. Which of the dots can you get to in four steps?
2. How many nodes could the new graph have, with 10,000 edges and 10,000 new nodes on each?
3. You are in the middle of a chain. What choices do you have there? So which nodes need timing?
4. How many steps does it take to cross an edge with `cnt` new nodes?
5. Show `settle` and take the first step. Nodes 1 and 2 have 1 and 8. Which one can't fall any more, and why?
6. Step through the rest of `settle`. Why did node 2 fall to 4?
7. You reach one end of a chain with 5 steps left. How many of its new nodes can you get to?
8. What about its other end? Show `fill`, then step through it. Which new node does neither end reach?
9. In the third row, both ends reach the same new node. How do you avoid counting it twice?
10. What does an end past the limit give?
11. How much work does each scan for the smallest count take? Show `heap`, then step through it. Why is the last entry skipped?

## Traps

- **Filling from one end only.** Ask: "Could you walk into this chain from its other end too?" Let them run `both-ends-reach`.
- **Adding both ends with no cap.** Ask how many new nodes the chain holds. Let them run `huge-budget-short-chain`.
- **Letting the steps left go below zero.** Ask what an end past the limit should give. Let them run `example-4`.
- **Making an edge as long as its number of new nodes.** Ask for the steps across an edge with no new nodes. Let them run `tie-at-limit`.

## Prerequisites

- Graphs given as lists of edges, and turning them into lists of neighbours.
- What a shortest route in a graph with lengths means.
- Pushing to a heap and popping its smallest item.

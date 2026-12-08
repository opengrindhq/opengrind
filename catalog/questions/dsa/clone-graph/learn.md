## Pattern

A depth-first or breadth-first walk, with a map from each original node to its copy.

## Key insight

Links go both ways, so the walk keeps reaching nodes it has already seen. The map is what tells it that a copy already exists. The copy must be recorded before the neighbours are visited, or the walk never ends.

## Questions that lead there

1. Start at the given node. What do you do with each of its neighbours?
2. In an undirected graph, what happens when you follow a link back to the node you came from?
3. What should the walk remember, and what should it do when it reaches a node again?
4. Why must the copy be stored before the neighbours are visited?
5. How many times is each node copied, and how many times is each link followed?
6. Could the same walk be done breadth first? What would change?

## Traps

- **Recording the copy too late.** Ask: "What happens when the walk comes back to this node through a neighbour?" Let them run `five-cycle`.
- **Stopping at the first neighbours.** Ask: "Which nodes does your copy reach?" Let them run `chain-trap`.

## Prerequisites

- Depth-first and breadth-first walks.
- Maps keyed by object identity.

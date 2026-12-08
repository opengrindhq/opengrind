## Pattern

Merge groups as edges arrive, and count how many merges really happen.

## Key insight

Every edge either joins two separate groups, which lowers the count by one, or links two nodes that are already together, which changes nothing. Only the first kind matters.

## Questions that lead there

1. If there are no edges at all, how many groups are there?
2. What does one edge do to that number?
3. Can an edge ever do nothing? Draw a small case.
4. For an edge, how would you tell whether its two nodes are already in one group?
5. Once you can answer that, how do you keep track of the groups as edges arrive?

## Traps

- **Counting every edge.** Ask: "What does the third side of a triangle do?" Let them run `triangle`.
- **Counting only groups that have an edge.** Ask what happens to a node with no edges. Let them run `loose-tail`.
- **Starting the count at zero.** Ask how many groups a graph with two nodes and no edges has. Let them run `two-nodes`.

## Prerequisites

- Lists of pairs and a single pass over them.
- Following a chain of references until it stops.

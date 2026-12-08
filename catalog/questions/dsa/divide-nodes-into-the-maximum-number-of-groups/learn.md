## Pattern

Search outward from every node, and use the rings it finds to count groups.

## Key insight

Two nodes joined by an edge must sit in neighbouring groups. A search in rings from one node gives each node the group of its ring, so any edge inside a ring means no split exists. And the best count for a piece comes from the start that reaches the farthest.

## Questions that lead there

1. Pick two nodes joined by an edge. Can they ever be in the same group?
2. If you give a start node group 1, which group must each of its neighbours have?
3. Which start node in a piece gives the most groups?
4. What does an edge between two nodes in the same ring tell you?
5. How many searches do you need to try every start, and how much does each one cost?

## Traps

- **Ignoring an edge inside a ring.** Ask: "A triangle has no valid split. What should your search do when it finds an edge whose two ends are in the same ring?" Let them run `odd-cycle-trap`.
- **Starting from one node per piece.** Ask: "On a three-node line, does it matter where you start?" Let them run `smallest-start-trap`.

## Prerequisites

- Searching a graph outward, one ring at a time.
- Connected pieces of a graph, and the idea of a shortest distance.

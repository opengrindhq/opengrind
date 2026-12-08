## Pattern

Choose the cheapest set of connections that reaches everything, where some connections are wells that start from nothing.

## Key insight

Add an imaginary source. Each well becomes a pipe from the source, and the problem is then a spanning tree over all the houses.

## Questions that lead there

1. Each house can dig or be piped. Does the choice for one house depend on the others?
2. What if you think of "dig a well here" as a connection to something outside the village?
3. Once every well is a connection, what is the cheapest set that reaches every node?
4. In what order should the options be considered?
5. How do you tell that an option would connect two houses that are already linked?

## Traps

- **Each house on its own.** Ask: "If both houses are cheaper to pipe than to dig, who digs?" Let them run `trap-local-greedy`.
- **One well for everyone.** Ask what happens to a group of houses that no pipe reaches. Let them run `trap-single-well`.
- **Zero-cost pipes.** Ask what a free pipe does to the number of wells needed. Let them run `edge-free-pipe`.

## Prerequisites

- Minimum spanning trees, and Kruskal's method.
- Union-find.

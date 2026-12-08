## Pattern

Two groupings of nodes that share some links: add the shared links first, then each side's own.

## Key insight

A road both travellers can use does double duty, so it is worth more than a road only one of them can use. Adding the shared roads first lets each one count for both. Then each traveller's own roads fill the gaps, and any road that joins nothing new for its owner can go.

## Questions that lead there

1. If you could keep only one road between two nodes, which kind would you keep, and why?
2. Suppose two travellers each need their own set of roads that reaches everyone. When can one set serve both?
3. What does a road that joins two nodes already connected for a traveller do for that traveller?
4. So in what order should the roads be considered? Why does the order matter?
5. How do you know, at the end, that both travellers reach every node?

## Traps

- **One grouping for both travellers.** Ask: "Does the second traveller see the same groups as the first?" Let them run `one-set-trap`.
- **Counting shared roads twice.** Ask: "If one road serves both, how many roads are really kept?" Let them run `two-nodes-shared`.
- **Own roads first.** Ask: "What happens to a shared road that arrives after the private roads?" Let them run `shared-after-private`.
- **Forgetting a disconnected traveller.** Ask: "Can the second traveller reach node 2 at all?" Let them run `two-nodes-bob-stranded`.

## Prerequisites

- Connected components of a graph.
- Union-find with path shortening.
- Greedy choices and why their order matters.

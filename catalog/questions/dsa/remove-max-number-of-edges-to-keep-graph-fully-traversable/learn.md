## Pattern

Union-find with two separate groupings of the same nodes, and a greedy choice: add the edges that serve both groupings first.

## Key insight

An edge both travellers can use does two jobs for the price of one. So add those first. Then each traveller's own edges fill only the gaps left. An edge that joins no two groups for anyone who can use it can go.

## Questions that lead there

1. Show `question`. Which edges can Alice use, and which can Bob use?
2. How would you find the answer with no cleverness at all? Show `every-set`, then step through it.
3. Two rows get both travellers across without a spare edge. How many edges does each row keep, and why?
4. How many rows would thirty edges make?
5. When is an edge no help to a traveller, given the edges already kept?
6. Alice and Bob use different edges. Can one record of the groups serve both of them?
7. Which kind of edge would you look at first, and why? Show `both-first`, then step through it.
8. How many useful edges does each traveller need for `n` nodes? What does each shared edge take off the total?
9. How do you know, at the end, that both of them reach every node?
10. How can the code tell quickly whether two nodes are in the same group?

## Traps

- **One grouping for both travellers.** Ask: "Alice has just joined those two nodes. Has Bob?" Let them run `one-set-trap`.
- **Counting a shared edge twice.** Ask: "If one edge serves both, how many edges are kept?" Let them run `two-nodes-shared`.
- **Own edges first.** Ask: "What happens when a shared edge arrives after the own edges?" Let them run `shared-after-private`.
- **Forgetting a stranded traveller.** Ask: "Can Bob reach node 2 at all?" Let them run `two-nodes-bob-stranded`.

## Prerequisites

- Connected groups of nodes in a graph.
- Union-find, with paths shortened on the way up.
- Saying why a greedy step is safe.

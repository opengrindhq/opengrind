## Pattern

Shrink a tree from its leaves inward until only the part that every walk must cover is left.

## Key insight

Once the coin-free leaves are gone, every leaf holds a coin, and that coin can be collected from two edges away. So two more layers of leaves can go. Every edge left is walked out and back.

## Questions that lead there

1. Show `question`. Standing on vertex 1, which coins can you collect without moving?
2. Fix a start. When must the walk step onto the next vertex, and when can it stay?
3. What does each vertex you step onto cost, if you must come back? Show `every-start`, then step through it.
4. Which starts tie for the fewest moves? What do they have in common?
5. How many visits is this for 30,000 vertices?
6. So we want the part every walk must cover. Which vertices can you rule out at once?
7. You remove a leaf without a coin. What may happen to its neighbour? Show `trim`, then step through it.
8. Now every leaf holds a coin. Must the walk go all the way to it?
9. How many layers can you remove before a coin is out of reach? Show `two-layers`, then step through it.
10. Why is every edge that is left walked exactly twice?
11. What if nothing is left after the two layers?

## Traps

- **Walking all the way to the coins.** Stopping after the coin-free leaves gives 10 on `short-ends-trap`, not 2. Ask from how far a coin can be collected.
- **Removing one layer, or three.** On `short-ends-trap`, where the answer is 2, one layer gives 6 and three give 0. Ask how far the coin is from the nearest vertex left.
- **Missing a new leaf.** Removing only the first coin-free leaves gives 10 on `example-3`, not 2. Ask what happens to a leaf's neighbour.
- **Forgetting the way back.** Counting each edge once gives 1 on `short-ends-trap`, not 2. Ask where the walk must end.
- **Going below zero.** On `pair-both-coins` no vertex is left, and the formula gives −2. Ask how many edges no vertices have.

## Prerequisites

- A tree stored as the list of neighbours of each vertex.
- What a leaf is, and counting the edges at a vertex.
- Processing a list of vertices that grows as you go.

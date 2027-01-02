## Pattern

Fix the middle of a sequence, then keep only the few best candidates for each end.

## Key insight

With the middle edge fixed, an end must avoid only two nodes: the other middle node and the other end. So among a node's top three neighbours, one is always free, and no later neighbour scores more.

## Questions that lead there

1. Show `question`. Which four nodes in a line would you pick, and what do they add up to?
2. A sequence has four places. Which two would you fix first, so that the rest is easy to choose?
3. Once an edge is in the middle, where can each end come from? Show `every-end`, then step through it.
4. What must you check before you accept a pair of ends?
5. One node is joined to 50,000 others. How much work is that?
6. Show `three-enough`, one stage at a time. Which nodes can take a neighbour away from this end?
7. So how far down the ordered list would you ever need to look?
8. Show `three-kept`, then step through it. At each step, why is the green node in the first list the one chosen?
9. A friend swaps any other neighbour in for a kept one. Can the sum go up?

## Traps

- **Keeping only two neighbours.** Both may be used, one in the middle and one at the other end. Let them run `second-neighbour-trap`.
- **The same node at both ends.** Two lists can hold the same node. Ask: "Are these four different nodes?" Let them run `complete-five`.
- **A middle node used again as an end.** Each middle node is in the other's list. Let them run `three-leaves-star`, where the answer is -1.
- **Ordering neighbours by number,** highest first. The order must be by score. Let them run `best-neighbour-low-number`.
- **Choosing one end first, then the other.** The best first end may be the one the other side needs. Taking each edge one way only, `example-4` then gives 23.

## Prerequisites

- Neighbour lists for a graph given as edges.
- Sorting by a value looked up elsewhere.
- Saying why swapping in a better candidate keeps an answer valid.

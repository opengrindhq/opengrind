## Pattern

A walk over a binary tree, children before their parent. Each node hands its parent one number, its branch's surplus, and adds up the moves on its child edges.

## Key insight

The edge above a branch is the only way in or out of it. So the moves on that edge are the gap between the branch's coins and its nodes. A node works out its own surplus from its coins and the two surpluses its children hand up.

## Questions that lead there

1. Show `question`. How many coins does the node with 4 have to give away? Where do they end up?
2. Following every coin is hard. What does a single move cross?
3. Pick the edge above the left branch. How many coins does that branch hold, and how many does it need? What must happen on that edge?
4. Show `one-edge`, then step through it. What would the number be if a branch had as many coins as nodes?
5. Could an edge ever need coins going both ways?
6. In that picture, which nodes were counted more than once? What could a child tell its parent, so nobody counts again?
7. A node knows its own coins and both children's surpluses. What is its own surplus? Why take away one?
8. Show `settle`, then step through it. At the top node, the surplus is 0. Why does it still add 4 moves?

## Traps

- **Counting one child only.** Ask: "Both children are short. Does one trip serve both edges?" Let them run `left-empty5`.
- **Counting only the coins going up.** Ask: "Where do the coins for an empty branch come from?" Let them run `left-empty5`.
- **Forgetting the coin a node keeps.** Ask: "What should an empty node with no children report?" Let them run `example-3`, where the answer is 0.
- **Counting spare coins, not moves.** Ask: "How many edges does one spare coin cross?" Let them run `example-2`.

## Prerequisites

- Recursion over a binary tree.
- A value a node works out from its children's values.
- Absolute value.

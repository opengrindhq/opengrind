## Pattern

Subtree sizes from a post-order traversal: finish both children first, then the node, and read the answer from the sizes around one node.

## Key insight

Player 1's node cuts the tree into at most three pieces. Player 2 can take one whole piece by starting next to that node, and can never take more. So player 2 wins exactly when the biggest piece holds more than half of the nodes.

## Questions that lead there

1. Show `question`. Player 1 holds the 4. Where would you start, and why?
2. How could you be sure, with no cleverness at all? Show `every-start`, then step through it.
3. In that picture, who gets a node that is equally far from both players? Why?
4. Every start above the 4 but one lost. What did they all leave free?
5. Can blue ever get to the other side of the red node?
6. So what does the red node do to the tree? Show `three-pieces` up to the piece above.
7. You want a whole piece for yourself. Which of its nodes do you start on? Now show player 2's start.
8. How many nodes must that piece hold for you to win?
9. How do you count the nodes below a child? What must be finished before a node can be counted?
10. How do you get the piece above without walking it? Show `count-pieces`, then step through it.
11. What if the biggest piece holds exactly half of `n`, rounded down? Show `just-short`, then step through it.

## Traps

- **Forgetting the piece above.** Ask: "If player 1 takes a leaf, where are all the other nodes?" Let them run `leaf-under-five`.
- **Accepting half, rounded down.** Ask: "Blue has 2 of 5 nodes. How many does red have?" Let them run `exact-half-tie`.
- **Counting player 1's own node in the piece above.** Ask what the three pieces and that node must add up to. Let them run `left-chain-middle`, where one extra node turns a loss into a win.

## Prerequisites

- Binary trees, and what a parent, a child and a leaf are.
- Recursion that returns a value from each subtree.

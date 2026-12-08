## Pattern

Walk the tree in mirrored pairs from the outside in, and change values only on the levels that need it.

## Key insight

Reversing a level means swapping each pair of nodes that face each other across the root. Those pairs sit one level below pairs that also face each other, so one recursion can carry both the swaps and the depth at once.

## Questions that lead there

1. What does reversing one level do to the nodes' positions, and which node ends up where?
2. Which two nodes face each other on level 1? On level 2?
3. If you swap the values of a facing pair, does the shape of the tree change?
4. How do the pairs on the next level relate to the pair you just handled?
5. Which levels should the depth count start from, and which count as odd?

## Traps

- **Reversing every level.** Ask what your swaps do to level 2. Let them run `seven-ascending`.
- **Stopping after level 1.** Ask how many odd levels a four-level tree has. Let them run `fifteen-deep`.
- **Counting the root as level 1.** Ask which level the root is on, and whether the question counts from 0 or from 1. Let them run `fifteen-deep`.

## Prerequisites

- Recursion over a binary tree, with the left and right subtrees handled together.
- Depth and level numbering from the root.
- Why swapping values is cheaper than rebuilding the tree.

## Pattern

Greedy merging: repeatedly join the two cheapest pieces, where the cost of a join is its total weight.

## Key insight

Each join pushes every symbol under the new node one bit deeper, so the join adds its total weight to the answer. Joining the two smallest weights first adds the least at every step, and no better tree exists.

## Questions that lead there

1. What does one extra bit cost a symbol that appears 100 times, compared with one that appears once?
2. In a code tree, which symbols should sit deepest?
3. When two pieces are joined, what happens to every symbol underneath them?
4. So what does a join cost, in terms of the weights being joined?
5. Which two pieces should be joined first to keep the running cost down?
6. After a join, how would you find the two smallest pieces quickly?

## Traps

- **Giving every symbol the same length.** Ask how many bits the rarest symbol really needs. Let them run `skewed-four`.
- **Joining the two largest weights.** Ask which pair ends up deepest in the tree. Let them run `three-skew`.

## Prerequisites

- Binary trees and reading a path from the root.
- A heap with insert and remove-smallest.
- An exchange argument, at least informally.

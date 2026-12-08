## Pattern

Work out the order of the picks in advance, then walk that order once and skip whatever has already been used.

## Key insight

Marking only removes positions from the candidates, never adds them back. So the order of the candidates by value never changes. One sorted walk gives every pick the rule would make, and the search for the smallest unmarked value in each round is not needed.

## Questions that lead there

1. Write the rule as a loop. How many times does it search, and how far does each search go?
2. Once a position is marked, can it ever become the smallest unmarked one again?
3. If you list all positions by value once, what does each round really need from that list?
4. When two unmarked values are equal, which of them does the rule choose, and why does that matter?
5. What is the cost of sorting once, compared with a search every round?

## Traps

- **Forgetting the left neighbour.** Ask which positions the picked one marks, on both sides. Let them run `trap-left-neighbour`.
- **Breaking ties the wrong way.** Ask which of two equal values the statement picks. Let them run `tie-left-first`.

## Prerequisites

- Sorting a list of indices by a key.
- Marking elements in an array and skipping them.
- Reasoning about what a greedy rule picks at each step.

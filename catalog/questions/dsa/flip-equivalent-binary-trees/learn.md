## Pattern

Two structures that may differ only by swapping the parts of some nodes. Pair up the parts, then compare each pair.

## Key insight

Within one tree every value is different. So each child in one tree has exactly one possible partner in the other tree, found by its value. At each pair of matching nodes, there is only one way to line the children up, and no choice to make.

## Questions that lead there

1. If the roots hold different values, what can you say?
2. What does a flip change, and what does it leave alone?
3. Could the children of the root in one tree be swapped to match the other? How would you check that?
4. If every value appears only once, how many children in the second tree can match a given child of the first?
5. So at a pair of nodes, when is the straight pairing right, and when is the swapped one?
6. What happens when neither pairing lines up?

## Traps

- **Only straight comparison.** Ask: "What if one flip at the root is all it takes?" Let them run `swapped-children`.
- **Only comparing values.** Ask: "Can the same values sit in different shapes?" Let them run `same-values-other-shape`.

## Prerequisites

- Recursion on binary trees, comparing two trees at once.
- Lookups by value, so a child can be found by its value.

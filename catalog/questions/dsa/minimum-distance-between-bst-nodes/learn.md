## Pattern

Put the values in order, then compare each value only with the one before it.

## Key insight

The two closest values in a tree are always next to each other when the values are listed from smallest to largest. A binary search tree already lists its values that way when you visit it left, then node, then right. So one walk, keeping the previous value, finds the smallest gap.

## Questions that lead there

1. Why might two nodes be close in value but far apart in the tree?
2. If you list every value from smallest to largest, which pairs can be the closest?
3. In which order do you visit a tree to get that list?
4. What do you need to remember as you walk, and how much of it?
5. Could a node ever be compared with a value that is not next to it in that list, and still give the answer?

## Traps

- **Only parents and children.** Ask: "Are the two closest values always a parent and its child?" Let them run `parent-trap`.
- **Forgetting the first node.** The first value visited has nothing before it. Ask what the code should do then. Let them run `two-nodes-far`.

## Prerequisites

- Binary trees and their left and right children.
- Binary search tree order: smaller values on the left, larger on the right.

## Pattern

Count the choices at each node of the tree, then multiply them.

## Key insight

The first value is fixed as the root. Each side of it keeps its own order, so the only choice at each node is how its two sides mix together. Those choices are independent from node to node, so the counts multiply, and each node's count is a number of ways to pick positions for one side among all the positions.

## Questions that lead there

1. Which value can never move, and why?
2. Inside the root's left group, does the order of the values matter for the tree?
3. If there are a values on one side and b on the other, how many ways can they be mixed?
4. What happens inside each side, and how do those choices combine with the root's?
5. How do you get the size of every subtree without recursing?

## Traps

- **Only the root.** Let them run `nine-balanced`. Ask whether a side can have its own arrangements.
- **Counting the original.** Let them run `two-rising`. Ask what the count should be when only one order builds the tree.

## Prerequisites

- Binary search tree insertion.
- Counting ways to choose positions, and the idea of the product rule.
- Modular arithmetic, and why intermediate products need the modulus.

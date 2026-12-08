## Pattern

Visit every node once, and check each one against the range of values it is allowed to hold.

## Key insight

A node must be compared with every ancestor where the path turned, not only with its parent. Visiting the nodes in the order that a valid tree would produce them sorted turns the whole check into one question: does each value beat the one visited just before it? One pair that does not is enough to fail the tree.

## Questions that lead there

1. What does a single node's check look like when you compare it only with its own two children?
2. Can a value in a left subtree be bigger than some ancestor it hangs under?
3. A node sits in the right subtree of 10, and its parent is 15. Which values must it be bigger than?
4. If you list the values by walking the left side first, then the node, then the right side, what do a valid tree's values look like?
5. How many values do you need to remember to check the next one?

## Traps

- **Checking only against the parent.** Ask: "Which values can a node in the right subtree of 10 be compared with?" Let them run `grandparent-trap`.
- **Allowing equal values.** Ask what the statement says about a value that equals one already seen. Let them run `equal-child`.
- **Missing a deep violation.** Ask whether a value deep in the left side is checked against the root. Let them run `deep-left-value`.

## Prerequisites

- Binary trees: children, leaves, and walking down from the root.
- Recursion, or a stack used in place of recursion.

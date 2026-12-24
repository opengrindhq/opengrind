## Pattern

Use the order of a search tree to settle a whole side with one look, then solve the same task on what is left.

## Key insight

Everything on a node's left is smaller than it, and everything on its right is larger. So a node below the range rules out its whole left side, and a node above the range rules out its whole right side. What is left of the other side takes the node's place.

## Questions that lead there

1. Show `question`. Which nodes have to go, and which one has a child that must stay?
2. Can you cut off a node out of range with everything under it? Show `lost-nodes`, then step through it.
3. Take a node below `low`. What do you know about every node on its left? What about its right?
4. What is the matching rule for a node above `high`?
5. When a node is in range, can you skip either side? Show `rule-out`, then step through it, asking which side goes before each step.
6. Look at 2 and 4 in that picture. Both go, one under the other. What ends up in the place of 2?
7. If one call trims a side, what should it hand back to the call above it? Show `hand-back`, then step through it.
8. What does a call hand back when nothing in its part is in range?
9. Which nodes were never looked at? How many can that be at worst?

## Traps

- **Dropping a node with everything under it.** A node out of range can still have nodes in range below it. Let them run `rebuild-trap`.
- **Moving up a child without checking it.** Ask: "The child of a removed node takes its place. Is that child in range?" Let them run `example-4`.
- **Checking only the root.** Nodes further down can be out of range too. Let them run `deep-cut`.
- **Going to the wrong side.** When the root is below `low`, the answer is on its right. Let them run `root-too-small`.
- **Reading the value of an empty tree.** When no node is in range, the search for a new root runs off the end. Let them run `nothing-left`.

## Prerequisites

- Binary search trees: smaller values on the left, larger ones on the right.
- A function that calls itself on a smaller tree, and uses what comes back.

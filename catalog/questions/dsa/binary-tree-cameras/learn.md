## Pattern

Solve the tree from the bottom up, and let each node report one of a few states to its parent.

## Key insight

A node that is not yet watched can only be fixed from above, by its parent. And a camera on a node watches its parent too, so when a child needs watching, a camera on the parent serves better than one placed lower. Only the states matter, not the exact cameras below.

## Questions that lead there

1. Take a single leaf. Who can watch it, and what must be true of its parent?
2. If a node's children are all watched, does the node itself still need a camera?
3. Which states can a node be in when its parent looks at it? How many are there?
4. If a child is not yet watched, what must the node above it do?
5. What happens at the root, which has no parent?

## Traps

- **Treating leaves as watched.** Ask who watches a leaf on a branch of its own. Let them run `leaf-trap`.
- **Forgetting the root.** Ask what happens to a root that is not watched once the walk finishes. Let them run `single-node`.
- **Counting only children.** Ask whether a camera on a child also watches its parent. Let them run `left-three`.

## Prerequisites

- Recursion on trees, and visiting children before the parent.
- Small state machines: a few labels that move from child to parent.

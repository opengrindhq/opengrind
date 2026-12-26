## Pattern

Changing a tree in place, where each node's new value needs its children's original values. Read everything first, then write, then list the tree in preorder.

## Key insight

A total must be added up from original values. Note every total while the tree is untouched, and no write can spoil one. One number per node is all that has to be kept.

## Questions that lead there

1. Show `question`. What does the root become? What does node 2 become?
2. What does a leaf become, and why?
3. Which nodes count for the root, and which lie further down? Show `count-too-deep`, then step through it. Why does only the root come out wrong?
4. Suppose the leaves are written first. What does node 2 read after that? Show `write-too-early`, then step through it.
5. You could build a second tree and leave the first one alone. What does it hold that you really need?
6. So what can you keep in place of a whole tree? Show `note-totals`, then step through it. Does any number in the tree change?
7. Now write the totals in. Show `write-totals`, then step through it. Why does it do no harm when node 3 loses its 3?
8. Does the order of the writes matter?
9. The changed tree must be listed in preorder. If a stack gives back the last node put on it, which child goes on first? Show `list-preorder`, then step through it.

## Traps

- **Writing over a child before its parent reads it.** Ask: "What does the parent read now?" Let them run `chain-three`.
- **Adding everything below a node.** Ask: "Is a grandchild one of the node's own two children?" Let them run `grandchild-trap`.
- **Leaving a leaf as it was.** Ask what a node with no children adds up. Let them run `two-nodes`.
- **Reading a child that is missing.** Ask what a node with only one child should add. Let them run `example-3`.
- **Putting the left child on the stack first.** Ask which child comes off first. Let them run `example-1`.

## Prerequisites

- Binary trees, and reading a tree given as a level-order list with `null` for a missing child.
- Walking a tree with a stack, and what preorder means.

## Pattern

A linear scan with an early exit. The input describes a tree, but the question needs only the values.

## Key insight

Every node is one entry in the list, so comparing the entries with `x` compares every node. The tree's shape never matters. The one exception is `x = -1`: that number marks gaps, so the answer is false at once.

## Questions that lead there

1. Show `question`. Which entries of the list are nodes, and what are the grey ones?
2. Which entries are the root's children? And which are the children of 8?
3. Suppose you want to visit the nodes one by one, as a tree. What has to wait while you look at one node?
4. Show `follow`, then step through it. How does each node find its children in the list?
5. Look at the entries that turned blue, then green. In what order did the nodes come out?
6. So what did the queue give us that the list didn't already have?
7. Does the question ask where the node is, or only whether it exists?
8. Show `scan`, then step through it. Why can it stop at 9?
9. Show `no-match`, then step through it. Why can't it stop after the first entry?
10. What should happen when x is -1? Show `gap-match`, then step through it.
11. Why is one check before the loop enough? Why does no other x need a check for gaps?

## Traps

- **Taking a gap for a node.** Ask what a -1 in the list stands for. Let them run `null-trap`.
- **Answering false at the first mismatch.** Ask what the unread entries could still hold. Let them run `example-1`.
- **Finding children by a formula, 2i + 1 and 2i + 2.** Ask how many entries a gap's children take in this list. Let them run `skewed-chain`.

## Prerequisites

- Lists and a single loop over them.
- Binary trees: root, child, level.
- A queue, for the first approach only: add at the back, take from the front.

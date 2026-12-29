## Pattern

Reading a tree straight from its preorder listing, where missing children are written down.

## Key insight

A missing child takes exactly one entry. So both of a leaf's missing children come straight after it, and nothing can stand between.

## Questions that lead there

1. Show `question`. In what order does the listing write a node, its left side and its right side?
2. Cover the tree. Which entry of the listing is the right child of 10? How did you know?
3. How would you put every entry back in its place? Show `fill-places`, then step through it.
4. Which node does the next entry always belong to? Why the newest one?
5. When can we say for sure that a node is a leaf, and not before?
6. How much can the pile hold when the tree is one long chain to the left?
7. Step through `fill-places` again and look at 15 and 30. How many entries after each leaf was it judged?
8. Could anything ever come between a leaf and its two missing children?
9. So what can we check without the tree or the pile? Show `three-entries`, then step through it.
10. Why isn't one entry after 10 enough to judge it?
11. The leaves come out in left-to-right order without sorting. Why?

## Traps

- **Checking only one entry after the value.** A node with just a right child has the same first entry as a leaf. Let them run `one-child-trap`.
- **Forgetting that a missing child is not a node.** Three missing children in a row look like a leaf of their own. Let them run `example-3`.
- **Stopping one entry too early.** The last leaf can be the third entry from the end. Let them run `single-node`.
- **Rebuilding the tree with recursion.** Ask how deep the calls go on a chain of 100,000 nodes, and what each call costs in memory.

## Prerequisites

- What a binary tree, a child and a leaf are.
- Preorder: a node first, then its left side, then its right side.

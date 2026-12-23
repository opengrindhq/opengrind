## Pattern

Walk the tree in preorder with a stack, writing each node's value and child count. Read it back with a stack of nodes still missing children.

## Key insight

Values alone can't say where one node's children end. A child count written with each value says it, so the reader always knows which node the next token hangs under: the last one opened that still misses a child.

## Questions that lead there

1. Show `question`. What must the string hold so a fresh codec can rebuild this exact tree?
2. Suppose you write only the values. Show `values-only`, then step through it. Why does 3 land in the wrong place?
3. Can you find a second tree that writes the same string, `1,2,3`?
4. So what does the reader need to know about a node besides its value?
5. What if a 0 closes each list of children? Try a root 5 with one child, 0.
6. Suppose each node also says how many children it has. Where does its list of children end?
7. Show `write-counts`, then step through it. Why are the children stacked last one first?
8. While reading, one node is waiting for children, and a new one arrives that has its own. Which should get the next token?
9. Show `rebuild`, then step through it. What has to be true for a node to leave the stack?
10. Why is the top of the stack always the right parent?
11. How long is the string for a tree of n nodes? What does it cost to write and to read?

## Traps

- **Writing only the values.** Ask: "How would the reader know that 3 is not under 2?" Let them run `trap-siblings`.
- **A zero as the closing mark.** Ask: "What if a child's value is the same as your mark?" Let them run `trap-zero-child`.
- **Mirrored children.** Ask which child is on top of the stack after all of them go on. Let them run `typical-mixed`.
- **Closing a node too early.** Ask when a node leaves the stack: before or after its last child is hung under it?
- **Recursion on a deep tree.** It is fine in idea, but ask how many calls are open at once on a path of 1000 nodes, and what Python's usual limit is.

## Prerequisites

- A stack: last in, first out.
- Trees where a node keeps a list of children, and walking one from the root.
- Splitting a string on a separator and joining a list into one.

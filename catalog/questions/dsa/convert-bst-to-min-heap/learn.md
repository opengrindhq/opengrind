## Pattern

Two walks of one tree. The first reads the values in the order one structure keeps them. The second writes them in the order the other structure needs.

## Key insight

A search tree gives its values in rising order for free: left side, node, right side. Write them back row by row from the top. Every parent is written before its children, so it gets a smaller value, and that makes a min-heap.

## Questions that lead there

1. Show `question`. No node moves. So what are we choosing?
2. Where is the smallest value in a search tree? Where must it go in a min-heap?
3. How could you put all the values in rising order? What would sorting them cost?
4. What do we know about the values on the left of a node, and on its right? So in what order should we read the tree?
5. Show `read-values`, then step through it. Why does the root wait until its whole left side is read?
6. Now the values must go back row by row. After the root and its two children, how do we know which node is next?
7. Show `fill-rows`, then step through it. When a node is written, where do its children go in the line?
8. Why is every parent smaller than its children at the end?
9. Why does the code copy the values out before it writes the first one?
10. What does the question want back? Step through `read-out`. Why doesn't this list rise?
11. What if we write the values in preorder instead? Step through `preorder-goes-wrong`. Is the result a min-heap? Is it the one we want?

## Traps

- **Writing the values back in preorder.** With two or three nodes it gives the right answer, so small tests pass. Ask which node gets the third value. Let them run `five-sorted`.
- **Reading a value after it was overwritten.** This happens when the code keeps the nodes but doesn't copy their values first. Ask what the root holds after the first write. Let them run `example-1`.
- **Returning the values row by row.** That list is just the sorted values. Ask what order the question wants back. Let them run `example-4`.
- **A stack in place of the queue.** The last node added is then served first, so the right child is written before the left one. Let them run `three-sorted`.

## Prerequisites

- The rule of a search tree and the rule of a min-heap.
- Inorder and preorder walks of a binary tree.
- Visiting a tree row by row with a queue.

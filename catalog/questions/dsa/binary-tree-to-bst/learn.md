## Pattern

Keep the shape and change only the values. Find the order in which the finished tree must rise, then write the values onto the nodes in that order, smallest first.

## Key insight

Read a node's left side, then the node, then its right side. In a search tree the values read this way only rise. So the smallest value goes on the first node read, the next on the second, and so on. Each node is written after its left side and before its right side, so smaller values end up on its left and larger ones on its right.

## Questions that lead there

1. Show `question`. No node may move. So what are we choosing?
2. Which node should hold the smallest value? Which one comes after it?
3. If we read left side, node, right side in a finished search tree, what do the values do?
4. Show `reading-order`, then step through it. Why does a node wait on the stack? What is wrong with the finished row?
5. How could you put these values in rising order by hand? Step through `insert-each`. How many values can one new value move?
6. For 100,000 nodes, how many moves is that? What would a library sort cost instead?
7. Show `write-back`, then step through it. When the root is written, what do we know about its left side? About the values still left?
8. What if we write the values top row first? Step through `level-by-level`. What does the root get, and what is left for its left child?
9. What if each node is written before its two sides? Step through `node-before-sides`.

## Traps

- **Writing back level by level.** The root gets the smallest value, so nothing smaller is left for its left side. Let them run `bfs-trap`.
- **Writing a node before its left side.** Ask which values must sit on the left of the root. Let them run `preorder-trap`.
- **Building a new, balanced tree.** The values come out right but the shape changes. Let them run `left-chain`, where every node has only a left child.
- **Reading by recursion.** On a chain it goes 100,000 calls deep. Ask what the call stack holds. Let them run `chain-tree`.
- **JavaScript's `sort()` with no compare function.** It compares numbers as text, so 5 lands after 30. Let them run `example-2`.

## Prerequisites

- Reading a binary tree with a stack: left side, node, right side.
- The rule of a binary search tree.
- What a library sort costs.

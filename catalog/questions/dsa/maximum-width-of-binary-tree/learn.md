## Pattern

Breadth-first search, a walk that finishes one row of the tree before it starts the next, where each node carries the number of its spot.

## Key insight

The spots under spot `p` are `2p` and `2p + 1`. So each node can carry its spot number, and an empty spot is just a gap between two numbers. A row's width is its last number minus its first, plus one.

## Questions that lead there

1. Show `question`. The third row has two nodes. Why is its width 3 and not 2? Why doesn't the last spot count?
2. How could you measure a row if you were allowed to draw all of its spots? Show `every-spot`, then step through it.
3. How long is each row compared with the one above? What happens in a tree with 40 rows?
4. Look at spot 1 in any row of that picture. Which two spots are under it? And under spot 2? What is the rule for spot `p`?
5. So what does a node need to carry for you to place its children? Which two nodes of a row decide the width?
6. Show `positions`, then step through it. Why does node 2 go to spot 5?
7. Node 5 goes to spot 1, not 11. What was subtracted, and why does no width change?

## Traps

- **Counting nodes.** Ask: "Does an empty spot between two nodes count toward the width?" Let them run `gap-between-children`.
- **Assuming the bottom row is the widest.** Ask: "Could a row in the middle be wider than the bottom one?" Let them run `narrow-bottom`.
- **Letting the numbers grow with depth.** Ask: "What is the number of a right child 60 rows down a chain of right children, if you never subtract anything?" Let them run `right-spine-pairs`. JavaScript gets a wrong answer there. Java and C++ overflow, though the test may still pass, and Python's numbers only grow.
- **Drawing every spot of a deep tree.** Ask how long the last row is when the tree has 40 rows. Let them run `deep-comb`.

## Prerequisites

- Binary trees: a node, its left and right children, and its depth below the root.
- Walking a tree one row at a time with a list.

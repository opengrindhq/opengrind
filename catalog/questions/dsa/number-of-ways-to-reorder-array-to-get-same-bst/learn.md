## Pattern

Count the free choices at each node of a tree, then multiply them.

## Key insight

The two sides of a node are never compared with each other, so they can be mixed in any way. With `a` values on the left and `b` on the right, that is `C(a + b, a)` mixes. Each side's own orders are counted by the same argument, and all the counts multiply.

## Questions that lead there

1. Show `question`. How does a list of values turn into this tree?
2. How would you count the matching orders with no cleverness at all? Show `every-order`, then step through it.
3. What do the orders that survive have in common? How many orders would 1,000 values have?
4. Show `walk-down`, then step through it. Which nodes does the 1 meet on its way down?
5. Does it matter to the 1 whether 6 came before it or after it? Why?
6. So how can the left values and the right values be mixed? Show `mix-two-sides`, one stage at a time.
7. There are six places after the root, and three left values. How many ways are there to pick their places?
8. Can anything inside the left side still move? What smaller question is that?
9. Why do the counts from different nodes multiply? Show `count-each-node`, then step through it.
10. Why does the code visit the values from last to first?

## Traps

- **Counting only at the root.** Let them run `nine-balanced`. Ask: "Can two values on the same side swap places without changing the tree?"
- **Thinking each side's order is fixed.** On the first example, ask whether 1 and 3 can swap. They can. Only a node and the nodes above it have a fixed order.
- **Counting the original.** Let them run `two-rising`. Ask how many other orders build that tree.
- **Forgetting the modulus until the end.** Ask how big the product gets on the way. In C++, Java or JavaScript, let them run `large-balanced`.

## Prerequisites

- Inserting values into a binary search tree.
- Counting the ways to choose `a` places out of `a + b`.
- Taking a remainder after each multiplication.

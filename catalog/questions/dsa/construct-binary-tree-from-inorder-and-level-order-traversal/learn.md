## Pattern

Split and repeat. The root of a piece cuts the inorder list into two smaller pieces of the same kind. The level order says which value is the root of each piece.

## Key insight

Level order lists a node before everything below it. So in any piece of the inorder list that holds one whole subtree, the value with the smallest place in the level order is the root.

## Questions that lead there

1. Show `question`. Which value must be the root of the whole tree, and which list tells you?
2. Find that value in the inorder list. What do the values before it have in common? And the values after it?
3. Look at the values after the root in the level order. Are the two sides kept apart there?
4. Take the values after the root in the inorder list, 8 and 9. Which one is higher in the tree? How do you know?
5. So how do you find the root of any piece? Show `bands` at its start, and ask what the columns and the rows are.
6. Step through `bands`, which runs the fourth example. Before each step, ask which value in the band will turn green.
7. When a band has one value, what is it? What does an empty band mean?
8. Why not just take the next unused value from the level order? Show `next-value`, then step through it.
9. How many values do the scans read when the tree is a chain? And when it is balanced?

## Traps

- **Taking the next unused level-order value.** Ask: "Is that value inside the piece you are building?" Let them run `level-trap`.
- **Using the first level-order value for every piece.** Ask: "Is the whole tree's root inside this smaller piece?" Let them run `perfect-7`.
- **Swapping the two sides after the cut.** Ask: "Which side does inorder list before the node?" Let them run `two-nodes-left`.
- **Leaving the root inside one of the pieces.** Ask: "Where does the right piece start, at the root or just after it?" Let them run `two-nodes-right`.

## Prerequisites

- What inorder and level order list, and in what order.
- Recursion, a function that calls itself on a smaller piece.
- A hash map, for looking up a value's place in one step.

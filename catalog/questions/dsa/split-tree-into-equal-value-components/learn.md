## Pattern

A bottom-up walk of a tree that adds up subtree sums, run once for each piece count that divides the total.

## Key insight

The number of pieces fixes what each piece must be worth. Then, going up from the leaves, every cut is forced: too little must stay joined, exactly enough must be cut off, and too much means this number of pieces is impossible.

## Questions that lead there

1. Show `question`. When you delete one edge, how many more pieces do you get?
2. How would you find the best split with no cleverness at all? How many sets of edges is that for 20 edges?
3. Does deleting edges change the total of all the values? So if there are 4 equal pieces, what is each one worth?
4. Show `piece-counts`, then step through it. Why is 7 thrown out before we look at the tree?
5. Why do we start with the largest number of pieces?
6. Now ask for pieces worth 6. Look at a leaf worth 3. Could it be a piece? What must happen to the edge above it?
7. A group is worth exactly 6. Why can't we leave it joined to the node above?
8. What if a group is worth more than it should be? Show `cut-from-leaves`, then step through it up to node 1.
9. Step through the rest. Why is node 2's group worth only 2, with two 6s hanging below it?
10. In what order must you take the nodes, and how do you get that order without recursion?
11. What if you skipped the "worth too much" check and only counted cuts? Show `forgets-the-top`, then step through it.

## Traps

- **Trusting the number of cuts.** Ask: "Two groups were exactly enough. What is the piece at the top worth?" Let them run `star-overshoot`, then step through its picture.
- **Letting a cut group still add to the node above.** Ask: "Once it is cut off, what does its parent get from it?" Let them run `equal-pair`.
- **Returning the number of pieces.** Ask: "How many edges do you delete to keep one piece?" Let them run `lone-node`.
- **Trying the smallest number first.** One piece always works, so the search stops there. Let them run `mixed-chain`.
- **Giving up after the first count that fails the walk.** Ask: "4 pieces failed. Does that rule out 2?" Let them run `two-branch-path`.

## Prerequisites

- Trees, parents and children, and a walk that finishes children before parents.
- Remainders, and which numbers divide a total evenly.

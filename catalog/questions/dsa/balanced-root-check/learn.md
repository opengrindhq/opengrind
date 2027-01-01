## Pattern

Link the nodes of a tree from its level-order list, then count how many layers each side of the root has.

## Key insight

The longest route down takes one node from each layer. So a side is as deep as its number of layers, and one trip down counts them.

## Questions that lead there

1. Show `question`. Which entries belong to the root? Which two belong to 3, and which two to 5?
2. How deep is the left side here? How deep is the right side? So what is the answer?
3. Suppose each node knew its parent. How could you measure the route from 6 up to the top of its side?
4. How would that give you the depth of a whole side? Show `climb`, then step through it.
5. Which nodes did the climb from 6 use again? What does that cost when the tree is one long line?
6. To go down in place of up, what must each node know? Show `link`, then step through it.
7. Why does the node found first also read its entries first?
8. If you have all the nodes of one layer, how do you get the next one? When do you stop? Show `count`, then step through it.
9. What should the count be for a side with no nodes?
10. Node 2 in the last picture is lopsided. Does that change the answer? Show `every-node`, then step through it.

## Traps

- **Checking every node, not only the root.** Ask: "Which two branches does the question compare?" Let them run `root-only-trap`.
- **Looking for the children of entry j at 2j + 1 and 2j + 2.** Ask: "Does a -1 have two entries of its own?" Let them run `matching-chains`.
- **Counting an empty side as 1 deep.** Ask: "How many nodes are on a route through nothing?" Let them run `zero-leaf`.
- **Comparing how many nodes each side has.** Ask: "Can two nodes side by side make a branch deeper?" Let them run `root-only-trap`.
- **Measuring depth with a function that calls itself.** Ask: "How many calls are open at once when the tree is one line of 49,999 nodes?" `skewed-chain` is that line, but the runner here allows very deep calls, so it may well pass.

## Prerequisites

- Binary trees: root, child, branch and depth.
- Reading a list by position.
- A queue, where the first item in is the first one out.

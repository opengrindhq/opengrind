## Pattern

Depth-first search on a tree: work out one value for each subtree once, then answer every pair of cuts from those values.

## Key insight

Cutting the edge above a node takes off its whole subtree. If one cut is below the other, the upper piece is the upper subtree with the lower one taken out. If not, the two subtrees are separate pieces. The rest of the tree is what remains of the total XOR.

## Questions that lead there

1. Show `question`. How many ways are there to choose two edges here? And in a tree of 1,000 nodes?
2. How would you score one pair with no cleverness? What does that cost over all the pairs?
3. Hang the tree from node 0. What does cutting the edge above node 3 take off?
4. What one number do you want for each node? In what order can you work them all out in one pass? Show `fold-up`, then step through it.
5. What is 6 XOR 1 XOR 1? So how do you take a part out of a whole?
6. Cut above nodes 1 and 3. What are the three pieces? Now cut above 2 and 3. What is different?
7. How could you tell those two cases apart without walking the tree? Show `blocks`, then step through it.
8. What do you check for each pair, and which three XORs follow? Show `every-pair`, then step through it.
9. Why is node 0 never one of the two nodes?

## Traps

- **Treating nested cuts as separate.** Point to `nested-cut-trap`, a different tree. Ask: "Here node 3 hangs from node 1, and you cut above both. Which piece does node 3 belong to?" Then let them run it.
- **Letting node 0 be a cut.** Ask which edge is above node 0. Let them run `three-in-a-row`.
- **Folding from the top down.** Ask whether a node's XOR is complete when it is passed to its parent. Let them run `example-1`.
- **Folding in number order.** Ask whether a parent always has a smaller number than its child. Let them run `example-4`.

## Prerequisites

- Trees as lists of neighbours, and what a root, a parent and a child are.
- Depth-first search with a stack.
- XOR, and why XOR-ing the same number twice cancels it.

## Pattern

Go through a tree in level order, give each node its depth from its parent, and compare the depths of the leaves.

## Key insight

In level order a parent always comes before its children. So its depth is already written when a child needs it, and one addition gives the child's depth.

## Questions that lead there

1. Show `question`. Which node is 75: which entry, and which number among the real nodes? Where are its two children?
2. What makes a node a leaf? Is 25 one?
3. Start from 90, at entry 10. How would you find its parent, with only the list?
4. How could you work out the depth of 90 from that alone? Show `climb`, then step through it.
5. Which links did the climbs from 50 and 90 share? What does that cost with a long chain above many leaves?
6. If you knew the depth of 75, how much work is left for 90?
7. In list order, can a node come before its parent? So what is already known when we reach a node? Show `give-depths`, then step through it.
8. Now you have every depth. Which ones matter for the answer? Show `check-leaves`, then step through it.
9. What does the set of depths hold when the answer is true?

## Traps

- **Looking for children at the entry, not at the node's number.** Ask: "75 is entry 6. How many real nodes come before it?" Let them run `typical-mixed`.
- **Calling a node with one child a leaf.** Ask: "One of its entries is -1. What does the other hold?" Let them run `example-1`.
- **Comparing only the leftmost and the rightmost leaf.** Ask: "What about a leaf between those two?" Let them run `first-last-trap`.
- **Following the links with a function that calls itself.** Ask: "How many calls are open at once when the tree is one line of 99,999 nodes?" Let them run `long-chain`.

## Prerequisites

- Binary trees: root, child, leaf and depth.
- Reading a list by position, and whole-number division.
- A set, which keeps each different value once.

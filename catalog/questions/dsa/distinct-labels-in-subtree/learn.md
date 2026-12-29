## Pattern

Number the nodes depth-first so each subtree is one stretch, then answer the stretches in one sweep, sorted by where they end.

## Key insight

When a label comes back, its older copy can be forgotten. Every stretch still to be answered ends here or later, so if it holds the older copy, it holds the new one too.

## Questions that lead there

1. Show `question`. Node 1's subtree is tinted. Which labels does it hold, and how many are different?
2. How would you answer one query with no cleverness? Show `every-walk`, then step through it.
3. Which nodes were walked more than once? What happens on a chain of 100,000 nodes with 100,000 queries?
4. Suppose you finish everything below a node before going anywhere else. If you number the nodes as you reach them, where do the nodes of one subtree land? Show `numbering`, then step through it.
5. Now each query is a stretch of labels. What goes wrong if you count its cells?
6. You read the labels from left to right, and a label comes back. Which of its two copies could a later stretch do without?
7. So in which order should the queries be answered? Show `sweep`, then step through it.
8. Write a 1 at each kept copy. Which two operations do you need on that row of ones and zeros? What does each cost on a plain list?
9. How can stored sums make both fast? Show `move-a-copy`, then step through it.
10. How do you get one stretch out of totals that all start at position 0? Show `count-a-stretch`, then step through it.

## Traps

- **Counting nodes instead of labels.** Ask what two nodes with the same label should add. Let them run `repeated-labels-trap`.
- **Leaving the older copy in place.** Every copy then counts. Let them run `star-same`.
- **Answering in the order given, after the whole sweep.** A copy past the stretch may have replaced the one inside it. Let them run `example-1`, and ask about node 2.
- **Leaving out the node asked about.** A leaf would hold no labels at all. Let them run `single-huge`.
- **Walking the tree with recursion.** Ask how deep the calls go on one long chain. Let them run `chain-max`.

## Prerequisites

- Walking a tree depth-first, with a stack or with recursion.
- Sets and hash maps.
- A Fenwick tree, or another way to change one value and add up a range quickly.

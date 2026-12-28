## Pattern

Visit every node after its children (post-order), so each node reads finished results from below and hands its own up.

## Key insight

Averages can't be combined, but sums and counts add. If every child hands up the sum and count of its subtree, each node can be checked at once.

## Questions that lead there

1. Show `question`. Which nodes count toward the root's average? Is it only the two just below it?
2. Node 3 holds more than the root. Does that settle anything?
3. How would you check every node with no cleverness? Show `every-node`, then step through it.
4. Which nodes were walked more than once? How bad does that get on one long path?
5. Show `two-sides` up to the two sides. If each side tells the root its average, can the root work out the average of everything below it?
6. Show the averages averaged. Why did node 3 count for too much?
7. So what should each side hand up instead? Now show the last line.
8. When is a node ready to be checked? In what order would you visit the nodes?
9. Show `hand-up`, then step through it. Before each step, ask for the next node's sum and count.
10. What can we do as soon as one node fails? Show `early-stop`.

## Traps

- **Letting a tie pass.** Ask: "What if the value equals the average?" Let them run `two-nodes-equal`.
- **Averaging the averages.** Ask what a side with one node should weigh against a side with four. Let them run `example-4`.
- **Looking only at the children.** The rule covers everything below. Let them run `example-4`, where the root's children average 8 but all its descendants average 2.4.
- **Checking only the root.** Each node has its own check. Let them run `middle-breaks`, where the root passes and a node under it fails.
- **Rounding the average toward zero.** In C++ or Java, -3 / 2 gives -1. Let them run `example-4`, where that makes a stable node fail.
- **Forgetting that a leaf has no average.** With a count of 0, both sides of the comparison are 0, and a strict check fails it. Let them run `single-node`.
- **32-bit integers.** The product can reach about 10¹⁴. Let them run `deep-chain`.

## Prerequisites

- Trees given as a list of parents, and turning that into lists of children.
- Walking a tree with a stack.
- What an average is: a sum divided by a count.

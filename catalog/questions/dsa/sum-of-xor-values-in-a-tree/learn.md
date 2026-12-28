## Pattern

Visit every node after its children (post-order), so each node uses finished totals from below and hands its own up.

## Key insight

XOR can be grouped in any way. So a child's total stands for its whole subtree, and a node needs only its own value and one number from each child.

## Questions that lead there

1. Show `question`. Which values go into the total of node 0? Which go into the root's?
2. How would you find every total with no cleverness? On one long path, how many times is the lowest value read?
3. What does XOR do to one column of binary digits? Show `two-ways` up to every value.
4. If we XOR the values of each side first, can we still get the root's total? Now show the totals from the children.
5. So what does a node need from each child?
6. When is a child's total ready to use? What does that say about the order of the nodes?
7. How could you list the nodes so that every parent comes before its children? Show `list-nodes`, then step through it.
8. From which end should we take that list? Show `fold-up`, then step through it. Before each step, ask for the parent's new total.
9. What goes wrong from the other end? Show `too-early`, and ask which values the root misses.
10. Where does the remainder belong, and why only there?

## Traps

- **Going from the root down.** Ask: "When a node goes into its parent, has it heard from its own children?" Let them run `chain-increasing`.
- **Using only the children's own values.** The total covers everything below, not one level. Let them run `binary-depth`.
- **Taking the nodes in number order, from the last to the first.** A parent can have a larger number than its child. Let them run `example-2`.
- **Starting at node 0.** The root is the node with parent -1. Let them run `example-2`, where it is node 1.
- **Leaving out the node's own value.** Ask what a subtree includes. Let them run `two-nodes`.
- **Taking the remainder of each total before it goes up.** That changes the binary digits the parent needs. Let them run `random-tree`.
- **Adding in 32 bits.** In C++ and Java, three totals of a billion already overflow. Let them run `modulo-wrap`.

## Prerequisites

- Trees given as a list of parents, and turning that into lists of children.
- Binary digits, and XOR of two numbers.
- Walking a tree level by level.

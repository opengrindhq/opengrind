## Pattern

Breadth-first search: finish one whole depth of a tree before starting the next. Then put the finished groups in the order the question asks for.

## Key insight

The answer starts at the bottom, but the tree can only be entered at the root. Every node below the root is a child of a node one depth up, so each depth can be built from the one above it. Save the groups from the root down, then reverse the list of groups.

## Questions that lead there

1. Show `question`, the tree first. Which nodes are at depth 2? Which group does the answer want first? Then add the groups.
2. Can you go straight to node 6 from where you start? Which way do the links go?
3. With no cleverness at all, how could you collect just the values at depth 2? Show `scan-each-depth`, then step through it.
4. How many of those walks pass through node 9? What happens on a chain of 2000 nodes?
5. Suppose you hold nodes 4 and 7, in order. Where are all the nodes at depth 2? Could one of them have a parent somewhere else?
6. You read node 4, then node 7. In what order do 2, 5 and 8 join the next list? Which child of one node goes first?
7. Show `build-then-turn`, then step through it, stopping before the last step. When does the walk stop, and what does `groups` hold?
8. What is still wrong with `groups`? Does anything inside a group have to change? Now show the last step.
9. How many nodes do you hold at once? Which shape of tree makes that largest?

## Traps

- **Forgetting the reversal.** Ask which group was saved first, and which one the answer needs first. Let them run `two-levels-left`.
- **Turning the values around too.** Ask whether each group was already left to right. Let them run `zigzag-typical`, where the first group must be 4, then 5.
- **Dropping a child.** Taking the right child only when there is no left one loses that child and everything below it. Let them run `balanced-seven`.
- **Right before left.** Ask what order the children join the next list in. Let them run `negative-values`.
- **Empty tree.** Putting a missing root in the list breaks on the first read. Let them run `empty-tree`.
- **A walk from the root for every depth.** It is correct, but slow on a tall tree. Ask how many nodes it visits on a chain of 2000.

## Prerequisites

- Binary trees: a node, its left and right children, and its depth below the root.
- Reading a tree written as a list one depth at a time, with `null` for a missing child.
- Building a list by adding at the back, and reversing a list.

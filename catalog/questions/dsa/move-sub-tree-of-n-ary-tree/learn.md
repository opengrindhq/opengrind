## Pattern

Climbing parent links to test whether one node is inside another's subtree, then changing one or two entries of a parent list.

## Key insight

Node q is inside p's subtree exactly when climbing from q meets p. In that case q must take p's place first. Then p can hang from q without closing a loop.

## Questions that lead there

1. Show `question`. Which nodes have a different parent after the move?
2. Forget this example for a moment, and say q is nowhere below p. How many entries of the list change? What happens to p's children?
3. Now q is below p, and you write that same one entry. What do you get? Show `closed-loop`: first the tree, then the direct move.
4. So you need to know whether q is below p. The list tells you each node's parent. Which direction is easy to follow?
5. When you climb from q, what are the two ways the climb can end? Show `climb-out`, then step through it.
6. Show `climb-in`, then step through it. What does meeting p prove?
7. Which of the two nodes has to move first, and where does it go?
8. Show `rehang`, then step through it. Where does the parent for q come from, and why must it be the old value?
9. What if p is the root? Which value does q get, and is it the right one?

## Traps

- **Always hanging p straight under q.** Ask: "Start at q and climb. Do you ever reach the root?" Let them run `chain-root-into-leaf`.
- **Losing p's old parent.** They change the input list and write p's entry first. Ask what q's new parent is read from. Let them run `balanced-into-own-child`.
- **Checking only whether p is q's parent.** Ask how far below p the node q can be. Let them run `example-4`.
- **Skipping the write when p is the root.** Ask which node has no parent after the move. Let them run `star-root-into-leaf`.
- **Searching down by scanning the whole list for each node's children.** Right, but too slow. Let them run `chain-root-into-tail-max`.

## Prerequisites

- Trees: root, parent, child, ancestor, subtree.
- A tree written as a list of parents, with -1 for the root.

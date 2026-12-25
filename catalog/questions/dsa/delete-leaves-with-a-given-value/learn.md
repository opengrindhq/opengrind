## Pattern

A post-order walk of a tree: every node is judged after its children, so one pass catches every cascade.

## Key insight

A cut can change only the node just above it. If both children are already judged for good, one look at a node settles it: it goes when no child is left and it holds the target.

## Questions that lead there

1. Show `question`. Which nodes can you delete right now?
2. After those are gone, look at the node above them. What has changed?
3. What is the simplest way to catch that? Show `sweeps`, then step through it. Why is the last sweep needed?
4. How many sweeps does a chain of 3,000 nodes take, if all but the root hold the target?
5. Why did the left 4 need a second look? What was still undecided the first time?
6. In what order would one look at each node be enough?
7. How can you get that order without recursion? Show `list-nodes`, then step through it. Why does every parent come before its children?
8. Read the list from its end. What must you do at each node? Show `settle`, then step through it.
9. What goes wrong if one walk judges the parents first? Show `one-walk`, and ask what is left behind.
10. What do you return when the root itself goes?

## Traps

- **Cutting the leaves once.** Ask what the node above a cut leaf looks like now. Let them run `chain-of-targets`.
- **Judging a node before its children.** Ask whether its children are settled yet. Let them run `zigzag-cascade`.
- **Forgetting to clear the link to a child that is gone.** The parent still looks as if it has a child. Let them run `duplicates-pile`.
- **Cutting every node that holds the target.** Ask whether it is a leaf. Let them run `root-with-children`.
- **Returning the root whatever happens.** The root can go too. Let them run `root-cascade`.

## Prerequisites

- Binary tree nodes with a left and a right child, either of which may be missing.
- What a leaf is: a node with no children at all.
- A stack, for walking a tree without recursion.

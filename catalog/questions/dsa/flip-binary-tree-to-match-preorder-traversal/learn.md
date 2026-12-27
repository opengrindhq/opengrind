## Pattern

A preorder walk that follows a target list, and settles one small choice at each node.

## Key insight

The value right after a node must be one of its two children. All values are different, so the voyage's next value matches one of them at most. If the left child is not next, a flip is the only way on. So every flip we make is forced, and forced flips are the fewest.

## Questions that lead there

1. Show `question`. In what order does the walk visit this tree now, and where does it first differ from the voyage?
2. If you tried every set of flips, how many sets could a tree of 100 nodes have?
3. The walk starts at the root. Which nodes could possibly come second? Show `one-choice`, then step through it.
4. Could a flip lower in the tree change what comes second?
5. Can both children match the next value in the voyage? What in the question rules that out?
6. So what do you check when you arrive at a node, and what do you check before going down? Show `match-walk`, then step through it.
7. At node 6 in that picture, why is there no flip?
8. What if neither child is the value wanted? Show `no-way`, then step through it.
9. Why can't a smaller set of flips work?
10. How many times does the walk reach each node?

## Traps

- **Never checking the node itself.** Ask: "You flipped. Does the walk match now?" Let them run `flip-trap`, where the code without the check returns two flips.
- **Flipping a node with no left child.** Ask what comes next when only the right child is there. Let them run `right-only`, where the extra flip shows up in the answer.
- **Returning the flips after a failed walk.** Ask what the caller should get when the walk stops halfway. Let them run `left-chain-bad`.
- **Giving each call its own copy of the position.** Ask: "The left side has just used up some of the voyage. Where does the right side start?" Let them run `complete-ok`.

## Prerequisites

- Binary trees: nodes, left and right children, and missing children.
- The preorder walk: node, left subtree, right subtree.
- Recursion, and a variable that every call shares.

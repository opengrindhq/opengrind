## Pattern

Matching brackets with a stack, where each open bracket carries the tree node it made.

## Key insight

The parent of a new node is the innermost pair still open. Keep the open nodes in a stack: an opening bracket adds one on top, and a closing bracket removes the top one.

## Questions that lead there

1. Show `question`. Which pair is node 3, and how do you know its parent?
2. Each opening bracket makes a node. Where in the string is the bracket of its parent?
3. Standing on an opening bracket, how could you find that parent by looking left? What would you skip? Show `look-back`, then step through it.
4. In its last step, which brackets were read before, for another node?
5. How much reading is that for a root with 9,999 leaves?
6. Every look back searches for the same kind of node. Which kind?
7. What does an opening bracket do to the list of open nodes? What does a closing bracket do? At which end?
8. So which node is the parent of the next opening bracket? Show `open-nodes`, then step through it.
9. What is left in the list after the last bracket?
10. What if you remembered only the last node opened? Show `never-up`, then step through it.

## Traps

- **Hanging a node under the last one opened, even after it closed.** Ask: "Which pair is this bracket directly inside?" Let them run `sibling-trap`.
- **Going all the way back to the root at a closing bracket.** One closing bracket closes one pair, so go up one level. Let them run `deep-branch`.
- **Numbering a node when its pair closes.** The number comes from the opening bracket, so a parent comes before its children. Let them run `example-1`.
- **Looking back with no record of open nodes.** It gives the right tree but reads closed pairs again and again. Let them run `wide-star`.

## Prerequisites

- A stack: adding to and removing from one end of a list.
- Matching brackets in a balanced string.
- Trees where a node keeps a list of children.

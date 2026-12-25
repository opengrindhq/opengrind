## Pattern

A preorder walk that writes text, with a stack of pieces that come later.

## Key insight

A node's value can be written the moment we reach it. Everything after it, parentheses included, waits on a stack in reverse, so the next piece to write is always on top.

## Questions that lead there

1. Show `question`. Which part of the string belongs to the left child, and which to the right?
2. What is the string of a node with no children?
3. A node has only one child. How would a reader of the string know which side it is on?
4. What if we leave out every empty pair? Show `missing-pair`, then step through it. Which two trees end up with the same string?
5. So when must an empty pair be written, and why does a node with only a left child not need one?
6. You could build each child's string first and join them. How often is a deep node's text copied then? What happens to the calls on a chain of 10,000 nodes?
7. You have just reached a node. What can you write now, and what has to wait?
8. Show `walk` at its start, then its first step. Why do the pieces go on in reverse?
9. Step through the rest of `walk`. Why does each closing parenthesis come up at the right moment?
10. On which tree does the list grow longest?

## Traps

- **Leaving out the empty pair before a lone right child.** Ask: "Which side would a reader put this child on?" Let them run `right-only-child`.
- **Writing an empty pair after a lone left child.** Ask what could be misread without it. Let them run `left-chain`.
- **Writing empty pairs for a leaf.** Ask what the string of one node looks like. Let them run `single-leaf`.
- **Putting the pieces on in the order they are written.** Ask which piece comes off first. Let them run `three-nodes`.

## Prerequisites

- Preorder: a node, then its left subtree, then its right.
- A stack: the last item put on is the first taken off.

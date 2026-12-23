## Pattern

Split and repeat: the root cuts both lists into two smaller problems of the same kind. Then a backward pass with a stack does it without searching.

## Key insight

The last postorder value is the root, and its place in the inorder list says which values are on each side. Read backwards, postorder gives a node, its right side, then its left side. Inorder read backwards says when a right side is finished, so each new value has one place to hang.

## Questions that lead there

1. Show `question`. What does postorder list last? What does inorder put on each side of a node?
2. Which value must be the root of the whole tree?
3. Find that value in the inorder list. Which values are on its left side, and how many are there?
4. In postorder, where does that left side sit? Where does the right side end?
5. After the cut, what is each side? Show `split`, then step through it.
6. What does finding each root cost? What happens when every node has only a left child?
7. Read postorder from the end. After a node, which side do you meet first?
8. You have just added a node, and the inorder walk from the end is not on it yet. What does that say about its right side?
9. Now the inorder walk is on the node just added. Where can the next value hang?
10. Which earlier nodes might you climb back to, and in what order? Show `backward`, then step through it.

## Traps

- **Building the left side first.** Ask: "Postorder is read from the end. Which side's values come next in that reading?" Let them run `balanced-seven`.
- **Taking the first postorder value as the root.** Ask: "Where does the root sit in a postorder list?" Let them run `chain-right-five`.
- **Hanging the new node on the top of the stack after a pop.** Ask: "Whose left side does the inorder walk stand in now?" Let them run `example-4`.

## Prerequisites

- What inorder and postorder list, and in what order.
- Recursion, a function that calls itself on a smaller piece.
- A stack, where the last one put on comes off first.

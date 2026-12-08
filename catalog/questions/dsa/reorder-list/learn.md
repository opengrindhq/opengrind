## Pattern

Split the list in two, change the second half, then combine the halves in an alternating order.

## Key insight

The finished list alternates between the front and the back. The back nodes come out in reverse order, so if you reverse the back half first, the weave is a simple alternation of two lists.

## Questions that lead there

1. Write out the answer for a list of six nodes. Which nodes come from the front, and which from the back?
2. Can you reach the back nodes from the head in one pass? What would a second pass cost?
3. Once the list is cut in two, what order do the back nodes need to be read in?
4. How do you find the middle of a list without knowing its length?
5. When you weave two halves, which link must you save before you overwrite it?

## Traps

- **Taking the back half forwards.** Let them run `even-count`. The first node after the front must be the last node.
- **Walking to the tail for every node.** Ask how many times the list gets walked. Let them run `large-random`, which is too slow.
- **Leaving the front half connected.** Ask where the last node of the front half now points. Let them run `odd-count`.

## Prerequisites

- Walking a linked list and changing its links safely.
- Fast and slow pointers.
- Reversing a linked list in place.

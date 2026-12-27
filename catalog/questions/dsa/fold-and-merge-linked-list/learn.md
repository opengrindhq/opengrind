## Pattern

Reversing part of a linked list in place, then walking two lists together.

## Key insight

The fold reads the second half forward and the first half backward. Turn the links of the first half, and both can be read forward, starting from the two nodes beside the fold.

## Questions that lead there

1. Show `question`. Which node lands on 2? Which pair comes next, and which comes last?
2. From the fold, which way do you read the second half? And the first half?
3. How would you find each node of the first half with no cleverness at all? How many steps is that for 100,000 nodes?
4. What stops you from walking back from 4 to 1?
5. What would have to change in the first half so that you could read it from 4? Show `turn`.
6. Before you point 5 at nothing, what must you save? Step through `turn` once.
7. How many passes do you need before you stop? Step to the end of `turn`.
8. Where are `prev` and `cur` now? What do you know about those two nodes?
9. What do you do with them, and where do they go next? Show `pairs`, then step through it.
10. Why does the new list start with a placeholder node? What do you return?
11. Why do both halves run out at the same moment?
12. What if no link is turned, and you walk both halves from the front? Show `same-order`, then step through it.
13. What does each pass cost, and how much extra memory is used?

## Traps

- **Pairing the halves in the same order.** Ask: "Which node of the first half lands on the first node of the second?" Let them run `typical-4`.
- **Moving on without saving the next node.** Ask: "You have just pointed this node back. How do you reach the one after it?" Let them run `example-1`.
- **Walking from the head to find the second half after the links are turned.** Ask where the head's link leads now. Let them run `example-2`.
- **Turning the second half.** The pairs are right, but the products come out last pair first. Ask which product the question wants first. Let them run `rising`.

## Prerequisites

- Walking a singly linked list and counting its nodes.
- Reversing a whole linked list with two markers and a saved next node.
- Building a new list by adding nodes at its end.

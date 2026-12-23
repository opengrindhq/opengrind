## Pattern

Two structures over the same items, with lazy deletion: mark an item as gone when one structure gives it up, and drop it from the other only when it reaches the end that is read.

## Key insight

The largest value can leave from the middle of the stack, and finding it there is the slow part. So don't find it. Give each push an id, keep the ids in a stack and in a max-heap, and mark an id as gone when either one gives it up. A gone id does no harm until it reaches the end that is read, and then dropping it is cheap.

## Questions that lead there

1. Show `question`. Which calls need only the top of the stack, and which need the largest value?
2. With only a stack, how would you find the largest value? Show `scan`, then step through it.
3. `peek_max` and `pop_max` read the same values, one after the other. What could we keep so the second look is cheap?
4. A max-heap has the largest value in front. Can it answer `top` and `pop` too? So what else do we keep?
5. `pop_max` takes a value from the front of the heap. Where is that value in the stack, and what would it cost to find it?
6. Does it have to leave the stack right away? When would leaving it there give a wrong answer?
7. How can the stack tell that its copy is the one that left, when two values are equal? Show `shared-ids`, then step through it.
8. When two values tie for largest, which one must be in front of the heap?
9. One call can drop many gone ids. How many can be dropped over the whole test?

## Traps

- **Taking the older copy of a tied maximum.** The copy nearest the top must go. Ask which id was pushed later. Let them run `tie-remove-top`.
- **Leaving the removed maximum in the stack.** Ask what is on top after the removal. Let them run `forgets-stack`.
- **Keeping only the current maximum.** Ask what the largest value is once that one is removed. Let them run `rising-values`.
- **Scanning on every call.** It is correct, but far too slow on a long test. Let them run `large-monotone`.

## Prerequisites

- A stack kept in a list, with its top at the end.
- A max-heap: reading the front in O(1), and adding or taking the front in O(log n).
- Storing pairs in a heap, so that the second part breaks a tie.

## Pattern

Find the middle with fast and slow pointers, reverse the back half in place, then walk in from both ends.

## Key insight

The back half has to be read backwards, and its links point the wrong way. Turn those links, and both ends of the list lead to the middle.

## Questions that lead there

1. Show `question`. Which node must match the first one? Which must match the second?
2. If these values were in an array, how would you check them? Show `copy`, then step through it.
3. The two ends matched there. Why wasn't that enough?
4. What did the array let you do that the list can't? What did it cost?
5. How could you find the middle without knowing the length? Show `middle`, then step through it.
6. Where does `slow` stop when the count is even? Show `middle-even`.
7. You are on the middle node, and the back half points forward. What could you change so that it reads backwards? Show `turn`, then step through it.
8. What must be saved before a link is turned?
9. Where does each walk start now, and when does it stop? Show `meet`, then step through it.
10. What happens at the first pair that differs? Show `differ`.

## Traps

- **Checking only the ends.** Ask: "What do the values inside have to do?" Let them run `inner-mismatch`.
- **Reading the back half forwards.** Ask which node must match the first one. Let them run `mirror-even`.
- **Stopping when the front walk ends.** Ask which walk is longer when the count is even. Let them run `two-equal`.
- **Running fast off the end.** Ask what the fast pointer needs before it can follow two links. Let them run `odd-palindrome`, then `mirror-even`.

## Prerequisites

- Singly linked lists: nodes with a value and a link to the next node.
- Reversing a linked list in place.

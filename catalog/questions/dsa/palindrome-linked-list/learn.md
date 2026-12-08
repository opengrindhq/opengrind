## Pattern

A sequence that must match itself from both ends, where the second end can be walked toward the first.

## Key insight

Only the first half needs checking against the second half, read backwards. Reversing that second half in place lets one walk from each end meet in the middle.

## Questions that lead there

1. What must be true of the first and last values of a palindrome? Is that enough?
2. Where is the middle of a list if you can only walk it forwards?
3. If you could look at the second half in reverse, what would you compare?
4. Can you reverse a part of a list without using extra memory?
5. What happens to the middle node when the length is odd?

## Traps

- **Only the ends.** Ask what the values inside the list must do. Let them run `inner-mismatch`.
- **Reading the second half forwards.** Ask which way the second half must be read. Let them run `mirror-even`.
- **Running off the end.** Ask what the fast pointer does when the list has an odd number of nodes. Let them run `odd-palindrome`.

## Prerequisites

- Singly linked lists: nodes with a value and a next link.
- Reversing a linked list in place.
- Fast and slow pointers.

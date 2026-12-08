## Pattern

Two structures that each cover the other's weak operation, kept in step with each other.

## Key insight

A list gives any member at random in one step, and removing its last value is cheap. Removing from the middle leaves a gap, but moving the last value into the gap closes it. A map from each value to its position then tells you where any value sits, so membership and removal stay quick.

## Questions that lead there

1. Which of the three operations is hard with a plain list? Which is hard with a plain lookup table?
2. To return a random member in one step, what must be true of where the values are stored?
3. When you remove from the middle, what does the list lose, and what could fill that gap in one step?
4. Once a value has moved, how would you find it again later?
5. What happens when the value you remove is the last one in the list?

## Traps

- **Removing the value that was added last.** Its slot is the end of the list, so there is nothing to move. Let them run `remove-last-value`.
- **Inserting a value that is already there.** The call must return false and change nothing. Let them run `duplicate-insert`.
- **Forgetting the moved value's position.** After a remove, the value that moved has a new index. Let them run `moved-position`.
- **Searching a list on every call.** It works on small tests and fails on big ones. Let them run `scan-killer`.

## Prerequisites

- Hash maps and their average constant-time lookups.
- Lists that grow and shrink at the end in constant time.
- Choosing a random index into a list.

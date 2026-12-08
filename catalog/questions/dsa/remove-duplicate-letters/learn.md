## Pattern

Build the answer one letter at a time, and undo an earlier choice only when undoing it is safe.

## Key insight

A bigger letter sitting before a smaller one can be dropped, but only if a copy of it appears later. Otherwise it has to stay, because the answer must contain every letter. Knowing the last position of each letter tells you which letters can still come back. A stack holds the answer built so far.

## Questions that lead there

1. Why can't you keep the first copy of every letter and be done?
2. If a smaller letter comes after a bigger one, when is it safe to drop the bigger one?
3. How do you know a letter will not appear again?
4. What order must the letters of the answer be in when you finish?
5. What do you need to store for each letter so that question 3 takes one lookup?

## Traps

- **Keeping the first copy of each letter.** Ask: "Could the first d in the string be dropped and the answer still contain every letter?" Let them run `first-copy-kept`.
- **Dropping a bigger letter without checking for a later copy.** Ask: "If the b is popped here, does a b ever come back? What happens to the answer if it does not?" Let them run `pop-drops-letters`.

## Prerequisites

- Stacks: push and pop at one end.
- Recording the last index of each letter in one pass.

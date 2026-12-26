## Pattern

One pass over a string that remembers one fact about the character before: was it a space?

## Key insight

Each segment has exactly one first character. It is a character that is not a space, with a space or nothing before it. Counting those counts the segments, and no text has to be stored.

## Questions that lead there

1. Show `question`. How many spaces are there, and how many segments? Why doesn't "spaces plus one" work here?
2. Say you cut the string at every space. What parts do you get? Show `split-parts`, then step through it.
3. Where does each empty part come from?
4. That way stores a copy of the text. Which part of it does the answer need?
5. What does every segment have exactly one of?
6. You are on one character. What must you know to tell whether it is the first of its segment?
7. Show `look-back`, then step through it. Why does the second space in a row add nothing?
8. What stands before the very first character? Show `from-first`. What should the flag be before the loop starts?
9. Does the last segment need a space after it to be counted?

## Traps

- **Counting spaces and adding one.** Ask: "How many spaces does the string hold, and how many segments?" Let them run `lead-and-trail`.
- **Counting the empty parts.** Ask: "What is between two spaces that stand side by side?" Let them run `double-space-gap`.
- **Starting the flag as false.** Ask: "Which character counts the first segment, and what stands before it?" Let them run `no-space-at-all`.
- **Counting a segment at the space after it.** Ask: "What if the string ends before that space comes?" Let them run `single-letters`.

## Prerequisites

- Looping over the characters of a string.
- Keeping a true-or-false value from one step of a loop to the next.

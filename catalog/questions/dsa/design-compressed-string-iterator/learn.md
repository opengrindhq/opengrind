## Pattern

Walk a run-length encoded input without expanding it: keep the current run, and how many of its items are left.

## Key insight

The counts can be far too large to expand, but you never need the expanded string. Keep each letter with its copies left, and the iterator only ever touches the current run.

## Questions that lead there

1. What does the compressed string look like? Can a count have more than one digit?
2. If you expand it, how long does the string get? What does a count of a billion do to memory?
3. What do you need to remember between calls so the next answer is right?
4. When is the current run used up, and what has to happen before hasNext can answer?
5. What should next return once every letter is gone?

## Traps

- **Reading a count one digit at a time.** Let them run `trap-multi-digit`.
- **Reporting more letters after the last copy.** hasNext has to look at the copies left, not at the position. Let them run `trap-has-next-after-end`.
- **Returning a letter instead of a space at the end.** Let them run `trap-next-past-end`.
- **Treating upper-case and lower-case as the same letter.** Let them run `mixed-case-typical`.

## Prerequisites

- Reading digits out of a string and turning them into a number.
- A list of pairs, and an index into it.

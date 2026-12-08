## Pattern

Cut a string into pieces from the front, and try each cut. Every choice leads to a smaller string of the same kind.

## Key insight

The sentences that can follow a position depend only on the position. So a suffix that several cuts reach needs to be solved only once.

## Questions that lead there

1. Starting at position 0, which words could be the first piece, and what is left after each?
2. Is the rest of the string a smaller copy of the same question?
3. What do you need back from that smaller question to build the full sentences?
4. Can two different cuts arrive at the same position with the same rest of the string?
5. If so, what does it cost to solve that rest again each time? What could you keep instead?

## Traps

- **Using each word once.** Ask whether a word may repeat in one sentence. Let them run `repeat-word`.
- **Taking the longest word first.** Ask what happens when the longest cut leaves a rest with no cut. Let them run `longest-first-trap`.

## Prerequisites

- Recursion and the base case that stops it.
- Hash sets for fast membership checks.
- Joining lists of strings into one sentence.

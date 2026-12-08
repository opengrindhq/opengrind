## Pattern

One pass over a string that keeps some characters and drops others.

## Key insight

Each character can be judged on its own: it is either the one to remove or it isn't. Keep the ones you want, in order, and the job is done in one walk.

## Questions that lead there

1. What must happen to the second copy of x, and to the third?
2. If you could look at one character at a time, what question would you ask about it?
3. What do you need to remember between characters?
4. Once you know which characters to keep, how do you get them out in order?

## Traps

- **Removing only the first copy.** Ask what happens to the second copy. Let them run `repeated-char`.
- **Dropping the last character.** Ask what the loop covers on its final step. Let them run `no-occurrence`.
- **Ignoring case.** Ask whether a capital A is the same character as a lowercase a. Let them run `case-sensitive`.

## Prerequisites

- Looping over the characters of a string.
- Building output one piece at a time.

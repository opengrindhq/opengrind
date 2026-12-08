## Pattern

Simulate a sequence of actions, but don't do the expensive part of each action when a cheaper bookkeeping change gives the same result.

## Key insight

Reversing the text on screen only changes which end of the text new letters land on. So you can store the letters in one order and keep a single flag that says whether the screen is reversed. Each faulty press flips the flag, and the screen is read off the stored order once, at the end.

## Questions that lead there

1. After one press of the faulty key, where does the next letter appear, at the start or the end of the screen?
2. What is different about the next letter after a second press?
3. Does a press have to move any letter that is already on the screen?
4. Where do the stored letters need to go so you never move them, and how does the flag tell you which end to use?
5. After the last press, what has to happen to the stored order before you return it?

## Traps

- **Forgetting the last reversal.** Ask whether the text is in screen order when the faulty key was pressed an odd number of times. Let them run `odd-presses-trap`.
- **Reversing only the newest text.** Ask what happens to the letters typed before an earlier press. Let them run `two-flips-trap`.

## Prerequisites

- Walking a string one character at a time.
- Adding to both ends of a list or double-ended queue.

## Pattern

Remember what you have passed in a hash set, so one look replaces a search to the left.

## Key insight

A digit is a repeat exactly when its value is already among the values read before it. Keep those values, and each digit needs only one look.

## Questions that lead there

1. Show `question`. Which of these digits also appear somewhere to their left?
2. The digit 2 is there three times. How many repeats does it give, and why not three?
3. How would you check one digit by hand? Show `look-left`, then step through it.
4. Why stop at the first match in a column?
5. For the last 2, which values did we read again that we had already read?
6. What could we write down as we go, so that we never look back?
7. How many different values can a digit have? Show `seen-set` at the start, with its ten boxes.
8. Box 2 is not marked when we first read a 2. What does that tell us, and what do we do next? Step through `seen-set`.
9. Should we check the box before marking it, or after?

## Traps

- **Counting values instead of digits.** A value that appears three times gives two repeats. Let them run `repeat-count-trap`.
- **Counting the first one too.** The first time a value appears, nothing to its left matches. Let them run `one-pair`.
- **Adding before checking.** Then every digit finds itself. Let them run `example-2`.
- **Comparing only with the digit next door.** The match can be further back. Let them run `example-1`.

## Prerequisites

- Turning an integer into text and looping over its characters.
- What a set does: add a value, and ask whether a value is in it.

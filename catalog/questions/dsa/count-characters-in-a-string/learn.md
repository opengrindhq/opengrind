## Pattern

A linear scan: one walk over the string that keeps a count.

## Key insight

Every character adds exactly one, whatever it is. So the count after the last character is the answer, and the string never has to change.

## Questions that lead there

1. Show `question`. How many characters do you see? Did you count the orange boxes?
2. Suppose you could only look at the first character and take it off. How would you count them all?
3. When do you stop? Show `copies`, then step through it.
4. Look at the rows. How many characters were copied to count only five?
5. Did we need a shorter string, or only to know where we are?
6. So what changes at each character, and what stays the same? Show `walk`, then step through it.
7. The last position is 4. Why is the answer 5?
8. What does your loop return for an empty string?
9. What if we added one only for letters? Show `only-letters`, then step through it.

## Traps

- **Counting only letters.** Ask: "Is a space a character?" Let them run `sentence`.
- **Returning the last position.** Positions start at 0, so it is one short. Let them run `single`.
- **Trimming the ends first.** Spaces at the start and the end count too. Let them run `padded`.
- **Stopping when one character is left.** When taking characters off the front, stop only when none are left. Let them run `single`.

## Prerequisites

- Looping over the characters of a string.
- Adding to a variable inside a loop.

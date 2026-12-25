## Pattern

One pass with a stack of standing letters: a letter goes on, and a digit takes the top one off.

## Key insight

The nearest standing letter to a digit is always the newest one still standing. So the letters can be kept on a stack, and the one a digit takes is on top, with no search.

## Questions that lead there

1. Show `question`. Which letter does each digit take?
2. Now try `aa11`. The second digit has another digit right beside it. How did you find its letter?
3. Which digit is the easiest to handle, and why is its letter always right beside it?
4. What if you cut that pair out and start again? Show `first-digit-out`, then step through it.
5. Look at the grey cells. What does each round read that an earlier round already read? This way is correct, so what does it cost on 50 letters followed by 50 digits?
6. Now read the string only once. When a digit arrives, which of the letters still standing is nearest?
7. So at which end of the standing letters do you add and remove? What structure does that? Show `standing-letters`, then step through it.
8. After that letter goes, which one is nearest for the next digit? Show `two-in-a-row`, then step through it.
9. When the string is over, how do you read the answer?
10. What goes wrong if a digit takes the letter after it? Show `right-letter`, then step through it.

## Traps

- **Taking the letter on the right.** Ask: "On which side of the 1 is the letter it takes?" Let them run `ab1c-trap`.
- **Dropping only the digits.** Ask: "What else goes when a digit goes?" Let them run `aa11`.

## Prerequisites

- Strings and one pass over their characters.
- Telling a digit from a letter.
- A list you can add to and take from at one end.

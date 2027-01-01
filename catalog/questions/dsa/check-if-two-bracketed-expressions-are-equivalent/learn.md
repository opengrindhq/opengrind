## Pattern

A stack of signs: read an expression once, and keep the sign of every bracket that is still open.

## Key insight

Without multiplication, an expression is a sum of letters, each taken some number of times. A letter's sign is the sign of the bracket it is in, times the sign in front of it. Two expressions are equivalent exactly when every letter has the same total in both.

## Questions that lead there

1. Show `question`. In `p-(q-r)`, is `r` added or subtracted in the end? Why?
2. How would you remove the brackets by hand? Which bracket is easiest to start with?
3. What is the sign of the first term in a bracket, when none is written? Show `remove`, then step through it.
4. Every bracket writes the whole string again. What does that cost for many brackets?
5. Do you need the new string, or only each letter's sign?
6. A bracket with a minus in front opens inside another such bracket. What happens to the letters in the inner one?
7. The inner bracket closes. Which sign do you need now, and where did you keep it? Show `signs`, then step through it.
8. A letter was added once and subtracted once. What should it count for when you compare?
9. Two totals differ for one letter. Which numbers would you pick to show that the results differ?

## Traps

- **Dropping the minus in front of a bracket.** Ask what sign c has in a - (b + c). Let them run `bracket-sign-trap`.
- **Flipping only the first letter of a bracket.** Ask which letters the minus covers. Let them run `example-2`.
- **Going back to plus when a bracket closes.** Ask which bracket the last a of -(a - (b) - a) is in. Let them run `example-4`.
- **Comparing totals without dropping zeros.** Ask what a - a is worth. Let them run `cancel-both-sides`.
- **Comparing only which letters appear.** Ask whether a - b and b - a are the same. Let them run `swapped-operands`.

## Prerequisites

- A stack: you add and take only at the top.
- A map from a letter to a number.
- Multiplying by -1 flips a sign.

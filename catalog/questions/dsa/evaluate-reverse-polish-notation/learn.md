## Pattern

A stack: finished values wait in the order they were finished, and each operator takes the two newest, in one pass from left to right.

## Key insight

An operator comes right after its two sides. The right side was finished last, so its value is on top. The left side's value is directly under it. A result is a finished value like any other, so it goes back on the stack.

## Questions that lead there

1. Show `question`. Which two values does each operator work on here?
2. In a longer list, which operator is always safe to work out first? Why are the two tokens before it plain numbers?
3. What can take the place of those three tokens? Show `collapse`, then step through it.
4. How much of the list does each pass read again? What if all the numbers come first?
5. After a pass, what kind of tokens stand before the new value? So do you ever need to go back to the front?
6. Read each token only once. Which values must you remember when an operator arrives, and which two does it take?
7. Which of those two is the right side? Show `waiting`, then step through it.
8. When the last operator arrives, the token before it is another operator. Where are its two sides?
9. A division comes out as -2.5. Which whole number do you keep? Show `toward-zero`.
10. What is on the stack after the last token, and why is it only one value?

## Traps

- **Swapping the two sides.** Ask: "Which of the two values was finished last?" Let them run `subtraction-order`.
- **Rounding a division down.** Ask: "What does your language do with a negative result that isn't whole?" Let them run `floor-division`.
- **Taking -7 for the minus operator.** Ask how the code tells the two apart. Let them run `single-negative`.
- **Taking the two tokens before an operator.** Ask what happens when one of them is an operator too. Let them run `typical-mix`.

## Prerequisites

- Lists and one pass over them.
- Integer arithmetic with negative numbers.
- A list you can add to and take from at one end.

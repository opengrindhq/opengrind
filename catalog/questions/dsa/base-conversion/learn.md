## Pattern

Reading a number from a string, left to right, with one total and a check on each character.

## Key insight

Treat the characters read so far as a complete number. A new character moves them all one place left, so the new total is the old total × base, plus the new value. A value that is not below the base ends the reading with -1.

## Questions that lead there

1. Show `question`. What are 1, A and 3 each worth on their own?
2. In the ordinary number 30, why is the 3 worth more than in 3? How many times more?
3. In base 3, what is each place worth, starting from the right?
4. How would you work out `1012` in base 3 by hand? What happens to those worths when the string starts with thousands of zeros?
5. You have read 12 in an ordinary number, and the next character is 3. How do you get 123 from 12 and 3?
6. What takes the part of 10 in base 3? Show `read-left-to-right`, then step through it. Why do the orange characters move?
7. Which characters can be used in base 10? Can A? Show `check-first`, then step through it.
8. Is a value equal to the base allowed? How is the number 2 written in base 2? Show `equal-to-base`, then step through it.
9. When every character can be used, can the total ever go down? So how big can it get?

## Traps

- **Skipping the check.** Ask: "Can F be used in base 8?" Let them run `letter-too-big`: they get 55, not -1.
- **Checking only the letters.** Ask: "Can 9 be used in base 8?" Let them run `digit-too-big`: they get 17, not -1.
- **Allowing a value equal to the base.** Ask: "Can 2 be used in base 2?" Let them run `digit-equal-base`: they get 4, not -1.
- **Returning the total read so far.** One bad character spoils the whole string. Let them run `example-3`: they get 2, not -1.

## Prerequisites

- Reading a string one character at a time.
- Turning a character into its value, such as A into 10.
- What the places mean in an ordinary number: ones, tens, hundreds.

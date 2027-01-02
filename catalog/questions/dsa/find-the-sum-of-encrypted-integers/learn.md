## Pattern

A digit loop: divide by 10 to take the digits of each number one at a time, and keep a small summary as you go.

## Key insight

Every digit of the encrypted number is the same. So it is the largest digit times 1, 11, 111 or 1111, with a 1 for every digit of the original.

## Questions that lead there

1. Show `question`. What does 45 become? What does 300 become?
2. Which two things about a number do you need before you can encrypt it?
3. How would you do it with the number written as text? Show `every-digit`, then step through it.
4. What happens to the zeros of 300, and why?
5. Every digit of 333 is the same. Which number do you multiply by 3 to get it? And by 5 to get 55?
6. Why does nothing carry in that multiplication? Show `times-ones`, then step through it.
7. How do you take the digits off a number without turning it into text?
8. You have `ones` equal to 11 and find one more digit. How do you get 111? Show `one-pass`, then step through it.
9. The digits come off from right to left. Why is that fine here?
10. What goes wrong if you multiply the largest digit by the number of digits? Show `added-not-placed`, then step through it.

## Traps

- **Adding the digit instead of placing it.** Largest digit times the number of digits gives 4 for 21, not 22. Ask what the 2 in the tens place is worth. Show the picture of this mistake, and let them run `two-digit-trap`.
- **Counting too few digits.** 1000 has four digits, so it becomes 1111. Code that stops at three places returns 111. Let them run `one-thousand`.
- **Carrying the largest digit over.** It must go back to 0 for every number. Let them run `single-digits`: the 5 after the 8 turns into another 8.
- **Leaving zeros alone.** A zero is a digit too, so it is replaced. Let them run `zero-digits`: 102 becomes 222, not 202.

## Prerequisites

- Remainder and whole-number division by 10.
- What each place in a number is worth: units, tens, hundreds.

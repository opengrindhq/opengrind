## Pattern

Follow the rules step by step, and keep a long number as text when only its digits matter.

## Key insight

The number can have 200 digits, but the rounds never need the number itself. They only need its digits, one at a time, and text already holds them side by side.

## Questions that lead there

1. Show `question`. What number do these letters make, and what does one round do to it?
2. How many digits can one letter write? Show `write-digits`, then step through it.
3. How many digits can 100 letters give? Does that fit in an integer in your language?
4. What do the rounds need from the number? Do you ever need it as an integer?
5. How would you do round 1 on the text? Show `round-one`, then step through it.
6. What is the largest total that round 1 can give? Is text still needed after that?
7. What do you get when you divide 16 by 10? Show `later-rounds`, then step through it.
8. Round 1 is already done. How many times should the loop for the later rounds run?
9. What should `j` add in round 1? Show `position-added-whole`, then step through it.
10. What happens to a single digit in the rounds that are left?

## Traps

- **Adding a position whole.** Ask: "What does j write in the number, and what does a round add for it?" Let them run `carry-into-two-digits`.
- **Returning after round 1.** Ask: "How many rounds have you done, and how many does k ask for?" Let them run `ijkl-two-passes`.
- **Doing one round too many.** Ask: "How often does your loop run when k is 1?" Let them run `carry-into-two-digits`.
- **Building the number as an integer.** Ask: "How many digits can your integer type hold?" Outside Python, let them run `all-z-max`.

## Prerequisites

- Reading a string one character at a time.
- Turning a letter into its position in the alphabet, and a digit character into a number.
- Division with a remainder.

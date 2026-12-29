## Pattern

Reading a number from left to right, digit by digit, with one running number. Here the digits are written as letters.

## Key insight

One more letter moves every digit already read one place left. So the new number is the old number times 10, plus the letter's value.

## Questions that lead there

1. Show `question`. What number is the word bd, and what is eb?
2. If you only added the letters' values, what would ba and ab give? Are they the same number?
3. In 21, what is the 2 worth, and why?
4. How can you tell what a letter's place is worth? Show `by-place`, then step through it.
5. The a in bad adds nothing. What happens to the number if you leave it out?
6. What does that method work out again for every letter?
7. Say you have read ba and its number is 10. Now a d comes after it. What happens to the digits you already have? Show `next-letter`, one part at a time.
8. What should the number be before any letter is read? Show `grow`, then step through it.
9. What is left to do once you have all three numbers?

## Traps

- **Adding the letters without their places.** Ask: "Are ba and ab the same number?" Let them run `letter-sum-trap`: they get true, not false.
- **Counting a as 1.** The first letter's value is 0. Ask: "What does a word made only of a's come to?" Let them run `example-3`: they get false, not true.
- **Reading a word from the wrong end.** The last letter then counts the most. Let them run `example-4`: they get false, not true. The first example can't catch it.
- **Joining the digits as text and never turning them into numbers.** Adding two texts puts them side by side, so 13 and 41 become 1341. Let them run `example-1`: they get false, not true.

## Prerequisites

- Place value in ordinary decimal numbers.
- Reading a string one character at a time, and turning a letter into its distance from a.

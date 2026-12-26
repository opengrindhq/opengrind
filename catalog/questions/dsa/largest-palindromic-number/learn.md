## Pattern

Count the copies of each digit, then build the best answer from the counts, taking the largest first.

## Key insight

A longer number is always larger, so every pair from 1 to 9 goes in. At the same length the first digits decide, so larger pairs go outside, and the largest spare takes the middle. Zeros go in only behind another digit.

## Questions that lead there

1. Show `question`. If you tried every number these digits can make, how many would there be?
2. Show `compare`, the first row only. What does a digit at the front need at the back?
3. Add the second row. Which of the two is larger, and do the digits matter?
4. Add the third row. The lengths are equal now, so what decides?
5. Does the order of the digits in `num` matter? What is enough to know? Show `tally`, then step through it.
6. Show `fill`, the start only. Which digits should take the outer places? Step once.
7. Zeros have a pair too. May they go in here, and where? Step again.
8. Which place faces no other digit, and what can stand there? Step to the end.
9. Show `zeros-alone`, the start only. Can the zeros go at the ends this time? Step through it.
10. What should `0000` return, and which line of the code returns it?
11. Once a trap has caught them, show `zeros-in-front` for zeros or `no-spare` for the middle. At which step does it go wrong?

## Traps

- **Zeros in front.** Ask what the first digit of the answer is. Let them run `zeros-cannot-lead`.
- **Any digit in the middle.** Ask how many copies of that digit the answer uses. Let them run `even-counts-no-middle`.
- **Forgetting the pair inside an odd count.** Three copies are a pair and a spare. Let them run `triple-leftover`.
- **All zeros.** Ask what is left when no digit has a spare and the left half is empty. Let them run `only-zeros`.

## Prerequisites

- Counting digits with an array.
- What a palindrome is, and the remainder `count % 2`.
- Building a string and reversing it.

## Pattern

Digit DP: count numbers up to a limit one place at a time. Here the ending is fixed, so only the part in front is counted.

## Key insight

A powerful number is a leading part followed by `s`. Walk the largest leading part that fits. A smaller allowed digit at one place leaves every later place free, so a whole block is counted with one multiplication.

## Questions that lead there

1. Show `question`. Can you name two powerful numbers in this range?
2. How would you count them with no cleverness? How many numbers does that test when `finish` is 10¹⁵?
3. Show `leading-parts`, one number taken apart, then every number with that ending. What changes from one to the next, and what never does?
4. Show the next group. Why does the right ending not make a number powerful? Then show the last group. Which ones are outside the range?
5. What is the largest leading part that keeps the number at most `finish`? How do you get it with one division?
6. Show `walk` and step to the first place. If the first digit is smaller there, do you still have to compare the next one?
7. How many choices does each free place have? What if two places were free, or three?
8. Step on. Which leading parts are still open after each place? What is left when every place has matched?
9. Which counted numbers are below `start`? How can the same count take them away? Step to the end.
10. What if a digit is above the limit? Show `stop` and step through it.

## Traps

- **Checking only the ending.** The limit holds for every digit, also in front. Let them run `one-digit-limit`.
- **Stopping short of finish.** Both ends of the range count. Let them run `single-number`.
- **Keeping the numbers below start.** They were counted on the way up to finish. Let them run `low-start`.
- **Forgetting the largest leading part itself.** When every place matches, one more number counts. Let them run `example-2`.
- **Going on past a digit above the limit.** No allowed leading part matches there any more. Let them run `one-digit-limit`.

## Prerequisites

- Place value: what it means for a number to end in some digits.
- Multiplying choices: two free places with 6 choices each give 6 × 6.
- Reading a number's digits from left to right.

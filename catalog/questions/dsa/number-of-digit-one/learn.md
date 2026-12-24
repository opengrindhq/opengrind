## Pattern

Digit counting: count one place at a time, and add up what each place gives.

## Key insight

The digit in a place runs through 0 to 9 in rounds, and every complete round has the same number of 1s there. The digits above say how many rounds are complete. The digit itself says what the last round adds.

## Questions that lead there

1. Show `question`. How many 1s does the number 11 add?
2. How would you count them with no cleverness at all? Show `one-by-one`, then step through it.
3. How many numbers would that read for a billion?
4. Look only at the units place of 0, 1, 2 and so on. How often does a 1 come up there?
5. And in the tens place? How long is one round, and how many of its numbers have a 1 there?
6. For 213, how many rounds of the tens place are complete? Which digits of 213 told you?
7. The round from 200 isn't finished. What does it add? Show `last-round`, one row at a time, and ask before each one.
8. In the middle row, why is it one more than the digit below?
9. What is left to do once one place is counted? Show `walk`, then step through it. Ask for each sum before showing it.
10. The number 11 gets counted at two places. Is that a mistake?

## Traps

- **Forgetting the plus one when the digit is 1.** Ask: "The digits below start at 0. How many numbers is that?" Let them run `one-only`.
- **Leaving out the complete rounds.** Ask what the digits above the place are for. Let them run `tens-and-the-units`.
- **Treating a digit above 1 like a 1.** Ask whether the round has already gone past its 1s. Let them run `two-hundred`.
- **Stopping before the top place.** Ask what happens when the place value equals n. Let them run `ten-to-the-ninth`.
- **Counting each number once.** Ask how many 1s are in 11. Let them run `example-2`.

## Prerequisites

- Place value, and splitting a number into digits with division and remainder.
- Why a loop over the digits of n takes O(log n) steps.

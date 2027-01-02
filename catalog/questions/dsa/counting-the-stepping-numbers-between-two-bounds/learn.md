## Pattern

Digit DP: choose a number's digits from the left, and store how many ways each kind of start can be finished.

## Key insight

Once a start is below the bound, only its last digit decides what may follow. So starts with the same last digit and the same number of places left share one stored count.

## Questions that lead there

1. Show `question`. Why does 21 count, but not 33 or 35?
2. Which digits can come right after a 4? After a 0? After a 9?
3. How would you list the stepping numbers up to 45 without testing every number? Show `grow`, then step through it.
4. 2 is below 20. Why must it still grow?
5. Each number grows in about two ways. What happens with 100 digits?
6. Suppose you could count from 1 up to any bound. How would that give you the range? Show `two-counts`, one row at a time.
7. Count up to 45. With first digit 2, is the last digit capped? With first digit 4? Show `cap`, then step through it.
8. Now count up to 5220. What may follow 12, and what may follow 32? Show `last-digit`, one row at a time.
9. So what is worth storing, and under what key?
10. 52 also ends in 2. Why can't it read the count stored for 12?
11. How many counts are stored for a bound of 100 digits?

## Traps

- **Not putting low back.** The count up to low holds low itself. Let them run `low-is-stepping`, which gives 2 instead of 3.
- **Keeping the cap after a lower digit.** Ask: "The number is already below the bound. What can the next digit be?" Let them run `seven-to-hundred`.
- **Sharing a stored count between a start that matches the bound and one below it.** Let them run `three-digit-band`, which gives 2 instead of 4.
- **Treating zeros in front as digits.** Then 3 looks like 03, which breaks the rule. Let them run `one-to-ninety-nine`, which comes out well below the right 26.

## Prerequisites

- Recursion, and storing answers so they are worked out once.
- Remainders, for keeping a count modulo 10^9 + 7.

## Pattern

Binary search on the answer: the zero count never goes down as `x` grows, so one try rules out a whole side.

## Key insight

The zeroes of `x!` are its factors of 5. The count changes only at multiples of 5, so each count is shared by five values of `x` in a row, or jumped over. Find the first `x` with at least `k` zeroes and check whether it has exactly `k`.

## Questions that lead there

1. Show `question`. Which values of `x` match when `k` is 2?
2. What has to be multiplied to make a zero at the end? Which of the two factors runs out first?
3. How many factors of 5 are in `25!`? Show `count-fives`, one stage at a time.
4. Going from 10 to 14, does the count change? So how many values of `x` share one count?
5. How would you find the `x` for `k = 6` by walking up? Show `walk`, then step through it.
6. What happens to the count at 25, and why is 5 crossed out?
7. So which answers are possible at all?
8. How many steps is the walk when `k` is a billion?
9. Can the count ever go down? If you try one `x` and it has too few zeroes, what else is settled?
10. How do you count the zeroes for one `x` without walking there?
11. Which `x` is surely large enough to start from? Show `search`, then step through it.
12. The search has stopped. What is still left to check?

## Traps

- **Counting one five for every multiple of 5.** Ask: "How many fives are in 25?" Let them run `gap-at-seventeen`.
- **Returning 5 without the last check.** Ask: "Does the `x` you found have exactly `k` zeroes, or more?" Let them run `example-2`.
- **Moving hi below a mid that has enough.** Ask: "What if `mid` was the first one?" Let them run `example-3`.
- **A 32-bit upper end.** In C++ or Java, ask how large `5 × k` can get. Let them run `k-limit`.

## Prerequisites

- Factorials, and splitting a number into its factors.
- Integer division, which rounds down.
- Binary search for the first value that passes a test.

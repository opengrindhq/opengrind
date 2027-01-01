## Pattern

Digit DP, counting numbers up to a limit place by place. Here each group is counted with a product, so no table is needed.

## Key insight

Once a number has a smaller digit than n at some place, it stays below n whatever follows. The places after it can take any unused digits, so one product counts them all.

## Questions that lead there

1. Show `question`. Which of these numbers doesn't count, and why?
2. How would you count them with no cleverness at all? Show `every-number`, then step through it.
3. n can be 2 billion. How long would that take?
4. Forget n for a moment. How many two-digit numbers have two different digits? Why isn't the first place ten choices?
5. And three digits? Show `shorter`, then step through it.
6. Now take numbers as long as 2408. Show `decided` with n only. If a number starts 21, can it still end up above n?
7. What if it starts 25? And 24? Show the rest of `decided`, one group at a time.
8. So after 21, what may the last two places hold, and how many ways is that?
9. Show `along-n` and step through it. Before each step, ask which smaller digits are still unused.
10. The walk reached the end of 2408. Which number have we not counted yet?
11. What if n repeats a digit on the way? Show `stop-at-repeat`.

## Traps

- **Leaving out n itself.** Ask: "Is 9 in the range when n is 9?" Let them run `nine`.
- **Letting a longer number start with 0.** Ask what number 0123 really is. Let them run `example-4`.
- **Counting smaller digits that are already used.** Let them run `example-4` and ask what goes in the last place after 240.
- **Stopping before the smaller digits are counted.** At a repeated digit, the smaller choices still count. Let them run `all-ones`: 10 is a fine start for a number below 1111.
- **Adding n when it repeats a digit.** Let them run `eleven`.

## Prerequisites

- Multiplying the choices at each place to count arrangements.
- Comparing two numbers of the same length from the left.
- Reading the digits of an integer.

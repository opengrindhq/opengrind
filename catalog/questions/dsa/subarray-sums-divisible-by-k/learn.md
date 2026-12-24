## Pattern

A running total from the front of the list, kept as a remainder, and a count of how many times each remainder has come up.

## Key insight

A piece's sum is the running total at its end minus the running total just before it. That is a multiple of `k` exactly when both totals leave the same remainder. So the pieces that end here are counted by one question: how many earlier totals left this remainder?

## Questions that lead there

1. Show `question`. Can you find a piece whose sum is a multiple of 6? Does a sum of 0 count?
2. How would you count them all with no cleverness? Show `every-piece`, then step through it.
3. How many pieces is that for 30,000 numbers?
4. Keep one total from the front of 2, -3, 4, 2. What is it after each number?
5. The total at the end is 5, and before the 4 it was -1. What does the piece 4, 2 sum to?
6. What do 5 and -1 each leave after taking out a multiple of 3? What happens to those when you subtract?
7. So what must be true of the totals before and at the end of a piece that counts?
8. How could you know how many earlier totals fit, without looking back? Show `matching-remainders`, then step through it.
9. Why does the table start with remainder 0 counted once?
10. What does `-1 % 3` give in your language? Show `signed-remainder`, then step through it.

## Traps

- **Forgetting the empty start.** Ask: "Which earlier total does a piece from the first number pair with?" Let them run `single-hit`.
- **A negative remainder.** Ask: "Do -1 and 2 leave the same remainder when you divide by 3?" Let them run `negative-then-positive`, then show the picture of the minus sign and step through it. Python's `%` has no such trap.
- **Remembering only whether a remainder was seen.** Ask: "If it came up twice, how many pieces end here?" Let them run `matches-twice`.
- **Counting only sums of exactly k.** Zero, -k and 2k are multiples too. Let them run `example-1`.

## Prerequisites

- Arrays and a single pass over them.
- Division with a remainder, including for a negative number.

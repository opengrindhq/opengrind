## Pattern

Factors come in pairs that close in on the square root, so count down from the root and stop at the first divisor.

## Key insight

As the smaller number of a pair grows, its partner shrinks, so the gap shrinks. The closest pair is the one nearest the square root. Counting down from the root meets it first.

## Questions that lead there

1. Show `question`. Which two numbers do we look at, and which row wins?
2. How would you find every pair for one number with no cleverness at all?
3. How many divisions could that take when num is a billion?
4. Show `nested-gaps` with the bars only. As the smaller number grows, what happens to its partner? What happens to the gap?
5. Where would the two numbers be equal? Show the square root.
6. Can both numbers of a pair be above the root? Can both be below it?
7. So where should the search start, which way should it go, and when can it stop? Show the closest pair.
8. Show `count-down`, then step through it. Why does 23 go all the way to 1?
9. For 24, why is it safe to leave three rows untested?
10. Does the second number always win? Show `first-stays`, then step through it.
11. How many divisions does it take now when num is a billion?

## Traps

- **Checking only the first number.** Ask whether the number two above num could have a closer pair. Let them run `plus-two-wins`.
- **Starting one below the root.** Ask what happens when a number is a perfect square. Let them run `example-3`.
- **Counting up from 1 and stopping at the first divisor.** Ask which number always divides, and how wide its pair is. Let them run `example-1`.
- **Keeping the last pair found.** The second pair must be compared with the first. Let them run `example-2`.

## Prerequisites

- Testing whether one number divides another, with the remainder operator.
- What a square root is, and rounding it down.

## Pattern

Bit manipulation: look at a number in binary, where one subtraction and one AND can replace a loop.

## Key insight

A power of two is a positive number with a single 1 in binary. Subtracting one turns the lowest 1 into 0 and the 0s after it into 1s, and leaves the digits before it alone. So `n & (n - 1)` is `n` without its lowest 1, and it is 0 only when that was the only 1.

## Questions that lead there

1. Show `question`. How do you get from one power of two to the next?
2. If 8 is a power of two, what does that say about 4? And if 6 isn't one, can 12 be?
3. How could you turn that into a loop, and when must it stop? Show `halve-to-one`, then step through it.
4. What is left at the end for 12? Show `halve-stuck`, then step through it.
5. What would that loop do with zero?
6. Write 1, 2, 4 and 8 in binary. What do they share that 6 and 12 don't? Show `in-binary`.
7. Show `lone-one` and take the first step. What did taking one away change in 8, and what is still 1 in both rows?
8. Take the second step. Now show `second-one`. Which 1 of 12 did the subtraction never touch?
9. Which number that isn't positive would pass this test, and how do you keep it out?

## Traps

- **Forgetting zero.** Ask: "What is half of zero, and is it even?" Let them run `zero-input`.
- **Counting ones and ignoring the sign.** Ask what is left of negative eight's digits when you leave out its minus sign. Let them run `minus-eight`.
- **Only checking for an even number.** Ask whether six is a power of two. Let them run `six`.
- **Stopping a list of powers too soon.** Ask for the largest power of two the input can be. Let them run `two-to-the-thirtieth`.

## Prerequisites

- Binary notation and place values.
- Bitwise AND, and subtraction with a borrow in binary.
- Simple loops over integers.

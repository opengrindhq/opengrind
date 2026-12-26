## Pattern

An arithmetic series, a sum of numbers that rise by the same step. Take the total of the whole range, then fix the part that has the wrong sign.

## Key insight

The total counts every multiple of `m` as a plus, but the answer needs a minus. Taking `num2` away once removes the multiples, and taking it away again makes them a minus. So the answer is the total minus twice `num2`.

## Questions that lead there

1. Show `question`. Which numbers go into `num1`, and which into `num2`?
2. Each number goes into the answer once. What decides whether it is added or subtracted?
3. Show `number-by-number`, then step through it. Before 6, ask what happens to the result.
4. How many steps does the loop take for `n = 1000`? What if `n` were a billion?
5. Show the first row of `take-away-twice`. Which numbers have the wrong sign for the answer?
6. Show its next two rows, one at a time. What is left after taking the multiples away once? And after twice?
7. Which multiples of 2 are there up to 9? How do you count them without listing them?
8. Show `half-the-boxes`, one part at a time. How many boxes does each row have once the copy is in?
9. How does the same picture give the total from 1 to 9?
10. Show `by-formula`, then step through it. Ask for each value before it appears.
11. Show `largest-only`. Which multiples did this version leave out, and what does that do to the answer?
12. What are `k` and `num2` when `m` is bigger than `n`?

## Traps

- **Stopping one short.** A loop that ends before n misses the last number. Let them run `two-by-two`, where that gives 1, not −1.
- **Taking away only the largest multiple.** Show the picture of it, and ask which multiples of 2 it left out. Let them run `last-multiple-trap`, where it gives 9, not −3.
- **Taking num2 away once.** That is num1 alone. Let them run `example-1`, where it gives 27, not 18.
- **Forgetting that 1 divides everything.** Ask what is in num1 when m is 1. Let them run `every-number-divisible`.

## Prerequisites

- Loops and remainders.
- Division that rounds down.

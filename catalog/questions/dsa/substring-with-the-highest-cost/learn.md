## Pattern

Kadane's algorithm: one pass that keeps the best piece ending at the current letter, and the best cost seen so far.

## Key insight

Two pieces that end at the same letter gain the same later letters, so whichever is ahead stays ahead. Only one needs keeping. If it costs less than zero, drop it and start fresh.

## Questions that lead there

1. Show `question`. What does each letter cost? Which letters need the list, and which don't?
2. How would you find the best piece with no cleverness at all? Show `every-piece`, then step through it. What is reused along a row?
3. How many pieces is that for 100,000 letters?
4. Now read the grid by columns. What do all the pieces in one column share?
5. Take two pieces that end at the same letter. Show `same-end` one stage at a time. What do the later letters do to the gap between them?
6. So when is the part in front worth carrying, and when should you drop it?
7. Show `walk`, then step through it. At the `y`, the kept piece falls below zero. When does it go, and why not sooner?
8. Why is the first `x` kept, although it costs less than zero?
9. The last running cost isn't the answer here. What else must you remember?
10. What if every letter costs less than zero? Show `below-zero`, then step through it.

## Traps

- **Forgetting the empty piece.** Starting the best at the first letter's cost gives a negative answer when every letter is negative. Ask what taking nothing costs. Let them run `negative-pair-trap`.
- **Never dropping the old piece.** Ask whether a good letter can come after a costly stretch. Let them run `example-2`.
- **Starting fresh at every letter.** That only finds the best single letter. Ask whether a negative letter can be worth taking. Let them run `example-1`.
- **Returning the last running cost.** The kept piece can fall after its peak. Let them run `example-4`.
- **Counting the alphabet from zero.** An unlisted a costs 1, not 0. Let them run `one-letter-default`.

## Prerequisites

- One pass over a string.
- Looking up a value by its key in a map or an array.
- Adding negative numbers.

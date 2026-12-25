## Pattern

A shape that grows by a simple rule. Count what each minute adds, then turn the sum into a formula. The formula is called a closed form: it gives the total without a loop.

## Key insight

Blue moves one step a minute. So the new cells of minute t are exactly the cells t − 1 steps from the first cell. They form four lines of t − 1 cells, so the minute adds 4 × (t − 1). The lines of one colour stack into a staircase, and two staircases fill a square of n × n except for one row. Two squares, less two rows, plus the first cell: 2n² − 2n + 1.

## Questions that lead there

1. Show `question`. Which cells turn blue in minute 3? Do the corners of the first cell turn blue in minute 2?
2. Show `every-minute`, then step through it. Which blue cells are checked for nothing? How does that waste grow?
3. Do we need the cells, or only how many there are?
4. In minute 3, how many steps is each new cell from the first cell? And in minute t?
5. Show `four-lines`, then step through it. How long is one line in minute 3? Why does each line gain one cell a minute?
6. So how many new cells does minute t add? What is the total for n = 4?
7. The loop adds 4 × 1, 4 × 2, 4 × 3. Show `two-squares`. Why does every row of the two staircases hold n cells?
8. How many rows are crossed out, and how many cells is that? What is left over?
9. How big is the answer for n = 40,000? Show `too-big` once they have a guess.

## Traps

- **Simulating the grid.** Ask: "How many blue cells would the set hold at n = 100,000?" It is about 20 billion. Let them run `max-minutes` against the simulation.
- **Adding 4 × t in minute t.** Ask: "How many new cells does minute 2 add?" It is 4, not 8. Let them run `example-1`: the slip gives 21, and the answer is 13.
- **Keeping the total in a 32-bit integer.** Ask: "What is the largest number it holds?" Let them run `overflow-past-32-bits`, where the total wraps round to a number below zero.

## Prerequisites

- Counting the steps between two cells when you move up, down, left or right.
- Adding up 1 + 2 + 3 and so on, up to a number.
- How big a number a 32-bit and a 64-bit integer can hold.

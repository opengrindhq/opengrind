## Pattern

Count the opposite, for every bit mask at once, and combine the counts with alternating signs.

## Key insight

A triple's AND contains a mask exactly when all three values contain it. So the triples that keep a mask are the cube of a simple count. Adding the cubes of masks with an even number of ones, and subtracting the rest, leaves only the triples whose AND is 0.

## Questions that lead there

1. Show `question`. What must be true of each column for a triple to count?
2. How would you count them with no cleverness at all? Show `every-triple`, then step through it.
3. How many triples is that for a thousand values?
4. Turn it round. Which triples keep a one in the last column? Show `one-mask` with its blue numbers.
5. Two numbers have that one. How many triples can you build from them? Now show the triples that keep it.
6. Start from all 27 triples and take away the cubes for 001, 010 and 100. Why is the result 10 and not 12?
7. Which triples did you take away twice, and how would you repair that? Show `signs`, one column at a time.
8. Why does every AND with a one in it cancel out to zero?
9. Now you need a count for every mask. If you know how many values equal each mask, how can one bit's pass help many masks? Show `fold`, then step through it.
10. Put the counts and the signs together. Show `add-up`, then step through it.
11. How many bits do values below 2^16 need, and how many steps is that in all?

## Traps

- **Stopping one bit early.** Ask for the largest bit a value can have. Let them run `top-bit-trap`.
- **Adding every cube.** Ask what happens to a triple whose AND has a single one. Let them run `one-with-six`.
- **Only subtracting the single bits.** Ask how often three 3s get taken away. Let them run `one-with-six`: it gives 10, not 12.
- **Swapping the two loops.** Ask which counts are finished when a mask reads them. Let them run `one-with-six`.
- **Leaving out repeated positions.** Ask whether one position can fill all three places. Let them run `lone-zero`.

## Prerequisites

- Binary digits, and what the AND of two numbers gives.
- Testing and setting one bit with shifts.
- Counting choices by multiplying: two choices in each of three places make eight.

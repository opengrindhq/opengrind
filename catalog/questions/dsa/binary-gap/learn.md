## Pattern

Read the bits of a number in one pass, remembering only the latest 1 bit.

## Key insight

A new 1 bit has only one neighbour among the bits already read: the latest 1 before it. Every older 1 has that one in between. So one remembered position is enough, and the largest of the measured distances is the answer.

## Questions that lead there

1. Show `question`. Which bits are 1, and what are their positions? How far apart are they?
2. Write 35 in binary. Which pairs of 1 bits are neighbours, and which pair isn't? Why not?
3. If you list every pair of 1 bits, how much of that work is wasted?
4. You read the bits from the right and reach a 1. Which of the earlier 1 bits can be its neighbour?
5. So what do you need to remember, and when does it change?
6. Show `scan`, then step through it. At position 1, why is it safe to forget position 0?
7. What happens at a zero? Where do the zeros show up in the distance?
8. How does the code read one bit of `n`, and how does it move on to the next?
9. Show `first-pair`. What does stopping early never read?
10. What is returned when there is only one 1 bit, and why does the code need no extra check for it?

## Traps

- **Returning the first distance.** Ask whether the first distance is always the largest. Let them run `trap-low-pair`, then show the picture of stopping at the first distance.
- **Keeping the smallest distance.** Ask which distance the question wants. Let them run `trap-low-pair`.
- **Measuring from the first 1 every time.** Ask what lies between positions 0 and 5 in 35. Let them run `trap-low-pair`: it gives 5, not 4.
- **Treating the first 1 as part of a pair.** Starting the remembered position at 0 measures from a bit that may hold no 1. Let them run `two` and `sixty-four`, where the answer is 0.

## Prerequisites

- Writing a whole number in binary, and the position of each bit.
- Reading the lowest bit with `n & 1`, and dropping it with `n >> 1`.

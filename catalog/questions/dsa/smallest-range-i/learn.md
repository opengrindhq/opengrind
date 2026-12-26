## Pattern

Find the smallest and largest values in one pass, then work out how far the two can move toward each other.

## Key insight

The smallest value can rise by `k` at most, and the largest can drop by `k` at most. So the spread can drop by `2k` and no more. Every other value can move in between them. If `2k` is more than the spread, every value can reach the same number, and the answer is 0.

## Questions that lead there

1. Show `question`. What is the spread of this list before any change?
2. Which values did you use to work that out? Would the spread change if 6 were a 7?
3. How do you find those two values without sorting? Show `find-ends`, then step through it.
4. To make the spread smaller, which way should the smallest value go? And the largest?
5. With `k` equal to 2, how high can the smallest value get, and how low can the largest get? Show `pull-in`, then step through it.
6. Can any list we make have a spread below 3? Why not?
7. What happens to 4 and 6? Can each one land between the two ends?
8. Take 4, 5 and 6, with `k` equal to 3. What does your sum give? Is that a spread? Show `ends-pass`, then step through it.
9. How does the code turn that into the right answer?

## Traps

- **Only one end moves.** Ask: "Can the smallest value also move?" Let them run `one-side-trap`.
- **A negative answer.** Ask: "What is the smallest spread a list can have?" Let them run `no-floor-trap`.
- **First and last taken as the ends.** Ask: "Is the smallest value always first and the largest last?" Let them run `inner-values`.

## Prerequisites

- Finding the smallest and largest values of a list in one pass.
- Adding and subtracting with negative numbers.

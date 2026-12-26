## Pattern

One pass with a running total: each cut's score comes from the one before it, not from a fresh count.

## Key insight

Moving the cut one place moves one character from the right part to the left. A 0 adds 1 to the score, and a 1 takes 1 away.

## Questions that lead there

1. Show `question`. If you cut before the character at position 1, which characters score?
2. How many places are there to cut a string of five characters? Why not six?
3. How would you find the best cut with no cleverness? Show `every-cut`, then step through it.
4. Each row reads the whole string. How many looks is that for 500 characters?
5. Put two neighbouring rows side by side. Which characters changed sides? Show `one-place-right`, its first part.
6. The cut passed a 0. What happens to the score? And if it passes a 1? Show the second part.
7. If every character starts on the right, what is the score? Is that a real cut?
8. So what do you need to know to get the next score? Show `moving-cut`, then step through it.
9. What would go wrong if the starting number could win? Show `empty-left`, then step through it.

## Traps

- **Letting a part be empty.** Ask: "Which cut gives that score, and what is on its left?" Let them run `ones-then-zero-pair`.
- **Counting the passed character on both sides.** Ask which part the character just before the cut belongs to. Let them run `one-zero`.
- **Counting only the zeros.** Ask what the right part adds to the score. Let them run `zero-then-ones`.

## Prerequisites

- Reading a string once from left to right, with a count carried along.
- Keeping the highest value seen so far.

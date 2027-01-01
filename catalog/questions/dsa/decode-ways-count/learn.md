## Pattern

One pass over neighbours, where each pair is judged by itself.

## Key insight

Every digit is a unit, so the total starts at the length. After that only pairs of neighbours can add to it, and each pair depends on nothing but its own two digits.

## Questions that lead there

1. Show `question`. Which single digits are units? Which pairs are?
2. How would you find every unit without missing any? Show `every-piece`, then step through it.
3. Where in the grid are all the green cells?
4. How many pieces are there for 100,000 digits? How many of them could ever be units?
5. Do you need to check the single digits at all? What can the total start at?
6. What is left to check? Show `pairs-only`, then step through it.
7. After 12 counts, where does the next pair start? Why there?
8. What would happen if you jumped past both digits? Show `jumping`, then step through it.
9. Does one pair's result ever change another's?

## Traps

- **Jumping past a counted pair.** Ask: "Which digits may start the next pair?" Let them run `rising`.
- **Leaving out 26.** Writing `< 26` misses it. Let them run `twenty-six`.
- **Letting 27 in.** Ask what the largest pair that counts is. Let them run `twenty-seven`.
- **Stopping one pair early.** Ask where the last pair starts. Let them run `two-ones`.
- **Counting ways to split the string.** That is a different question. Let them run `example-1` and list the six units.

## Prerequisites

- Looping over a string by position.
- Turning two digit characters into a number: ten times the first, plus the second.

## Pattern

Index arithmetic on a circular array: work out where a move ends with one sum, then bring it back into range with a remainder.

## Key insight

A whole lap changes nothing. So the move from `i` ends at `i + nums[i]`, give or take whole laps of `n`, and the remainder by `n` is the landing position.

## Questions that lead there

1. Show `question`. Position 0 holds 1. Where does it stop, and what goes into the result?
2. What comes after the last position? What comes before position 0?
3. How would you find each answer with no cleverness at all? Show `walk`, then step through it.
4. Why do the answers go into a separate array?
5. In an array of 5, where do 7 steps right take you, compared with 2 steps right?
6. If the array never ended, which number would the move from position `i` reach?
7. Show `laps` at its start. What do all the numbers in one column have in common?
8. Step through `laps`. How do you get from the orange number to its column without drawing the grid?
9. What happens to a position that holds 0? Does it need its own case?
10. What does your language give for `-1 % 5`?

## Traps

- **Moving right for every value.** Ask: "Which way does a negative value move?" Let them run `left-moves-count`.
- **Trusting `%` on a negative number.** In C++, Java and JavaScript it can give a negative position. Let them run `left-moves-count` in one of those.
- **Adding one lap and stopping there.** Ask how far left a move can go in a short array. Let them run `limits-both-signs`.
- **Writing answers into the given array.** Ask what a later position reads once an earlier one has changed. Let them run `example-1`.

## Prerequisites

- Arrays, and building a new one in a single pass.
- The remainder of a division.

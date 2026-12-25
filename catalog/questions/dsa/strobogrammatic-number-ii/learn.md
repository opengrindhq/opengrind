## Pattern

Build every answer directly, one choice at a time, so that every choice keeps the rule. Here one choice is a pair of digits, and it fills two places at once.

## Key insight

A half turn swaps the first place with the last, so the first digit decides the last one. Choose digits as pairs, starting with the outer places and moving inward. Every mix of pairs is an answer, so nothing has to be checked.

## Questions that lead there

1. Show `question`. Which digits can be turned at all, and what does each one become?
2. How would you check one number? Where does its first digit land after the turn?
3. How would you find all of them with no cleverness? Show `every-number`, then step through it.
4. How many numbers would that try for 14 digits?
5. Look at the grid once more. How many answers can one row hold, and why?
6. So once you choose the first digit, what is left to choose about the last one?
7. Which pairs can fill two places that swap? Which of them can't be the outer pair?
8. The outer pair is chosen. What do you do with the places inside it? Show `pairs`, then step through it.
9. With an odd number of digits, where does the middle one land? Which digits can it be? Show `middle`, then step through it.
10. How many numbers come out for 4 digits, and for 14?

## Traps

- **A zero in front.** Ask: "Can your outer pair be two zeros?" Let them run `four-digit-zeros-trap`.
- **No zeros inside.** Ask whether 1001 is in their list for 4 digits. The same test, `four-digit-zeros-trap`, catches it.
- **A 6 or 9 in the middle.** Ask what 11911 reads after the turn. Let them run `odd-middle-trap`.
- **The right part joined the wrong way round.** It was filled from the last place inward. Ask which of its digits belongs last. Let them run `four-digit-zeros-trap`.
- **Dropping the number 0.** Ask what the answer is for one digit. Let them run `one-digit`.

## Prerequisites

- Building a list of strings by extending each one.
- Finding the opposite place in a string: place `i` and place `n - 1 - i`.

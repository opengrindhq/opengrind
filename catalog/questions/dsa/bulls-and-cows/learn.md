## Pattern

Set the exact matches aside, then compare how many of each digit are left on the two sides.

## Key insight

Which copy of a digit pairs with which never matters. Once the bulls are out, each digit makes as many cows as the smaller of its two counts, one count for the secret and one for the guess.

## Questions that lead there

1. Show `question`. Which positions are bulls?
2. The guess has two 1s and the secret has one. How many cows can the 1s make?
3. How would you count the cows with no cleverness at all? Show `pairing`, then step through it.
4. The last digit of the guess is a 2, and the secret has a 2. Why is it not a cow?
5. How many checks can that take for 1,000 digits?
6. If the secret had two free 1s, would it matter which one a guess digit took?
7. So what is enough to know about each digit on each side? Show `tally`, then step through it.
8. Why does a bull change neither row of counts?
9. One side has two free 1s and the other has one. How many pairs, and which side decides? Show `settle`, then step through it.

## Traps

- **Counting a bull again as a cow.** Ask: "Is a bull also a digit the two strings share?" Let them run `forgot-bulls`.
- **Letting one secret digit pay for many guess digits.** Ask: "How many guess digits can one 1 in the secret pair with?" Let them run `guess-repeats`.
- **Taking the larger count.** Ask: "If one side has two 1s and the other has one, who does the second 1 pair with?" Let them run `example-4`.

## Prerequisites

- Reading two strings by position in one loop.
- A list of ten counts, with the digit as the position.

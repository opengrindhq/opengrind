## Pattern

Count the ways with a running total along the string. Each position adds the counts of the places where its last number could start.

## Key insight

No number in the list has more digits than `k`, and a number with more digits than `k` is bigger than `k`. So the last number before any position is only ever a few digits long. That keeps the work to a fixed amount per position.

## Questions that lead there

1. How many lists print just the first digit? How many print the first two digits?
2. For the first four digits, which pieces can end the list? Name where each one starts.
3. Which pieces can never be valid, whatever comes before them?
4. How many digits can one number in the list have at most? How do you know?
5. If you know the count for every earlier position, how do you get the count for this one?

## Traps

- **Matching the digit count of k.** Ask: "Is 25 small enough for k equal to 10, since both have two digits?" Let them run `digit-count-trap`.
- **Capping pieces at nine digits.** Ask how long a piece can be when k is 1000000000. Let them run `ten-digit-piece`.
- **Letting a piece start with 0.** Ask what the list `[1, 0]` would look like printed. Let them run `zero-after-one`.

## Prerequisites

- Counting arrangements with a running total.
- Comparing numbers by their digit count before their value.

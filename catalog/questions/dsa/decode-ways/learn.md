## Pattern

Count the ways to split a sequence, where the count for each prefix is built from the counts of the prefixes just before it.

## Key insight

The last piece is either one digit or two digits. So the number of ways for a prefix is the number of ways for the prefix without its last digit, plus the number of ways for the prefix without its last two digits. Only two values are ever needed at a time.

## Questions that lead there

1. How many ways does a single digit have, and when is it zero?
2. Take the first two digits. How many cuts are there, and which of them are valid?
3. If you know the count for the first five digits, what does the sixth digit add?
4. Which two earlier counts does the next step need?
5. What is a pair that starts with zero worth, and why?
6. What does the loop return at the end?

## Traps

- **Pairs that start with zero.** Ask: "Is 06 a code?" Let them run `ten-six`.
- **A lone zero.** Ask: "Does a zero stand for any letter by itself?" Let them run `trailing-ten`.
- **Strings that cannot be cut.** Ask: "What should the count be when a zero has no partner?" Let them run `zero-run`.

## Prerequisites

- Reading a string one character at a time.
- Counting by adding the cases for the last piece.
- Turning a recursive count into a loop that keeps only what it needs.

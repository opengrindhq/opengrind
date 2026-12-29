## Pattern

Build the answer for the whole string from the answers for its prefixes, its first few digits, shortest first. This is dynamic programming.

## Key insight

Every cut of a prefix has a last piece. If that piece is beautiful, this way costs one more than the best answer for the digits before it. So one saved number for each prefix is enough.

## Questions that lead there

1. Show `question`. Where would you cut this string, and what is each piece worth?
2. Would you always take the longest beautiful piece? Try it on `11001110001`. What is left after the first piece?
3. No single choice is safe. At one position, which pieces could come first, and what is left after each?
4. Show `tries`, then step through it. What does the number in each box mean, and what does ∞ mean?
5. What do the two orange boxes have in common? Does the answer from position 7 depend on how we got there?
6. Look at the end instead. If you knew the last piece of a prefix, what would you need to know about the digits before it?
7. What is the answer for no digits at all?
8. Show `boxes`, then step through it. Why is every box we read already final?
9. Why can no cut ever reach box 6?
10. At box 7, two last pieces compete. Which box does each one read?
11. How many pairs of a start and an end are there, and what does checking one cost?

## Traps

- **Taking the longest piece first.** Ask: "Can the digits left over be cut at all?" Let them run `greedy-trap`.
- **Adding one to the marker for a prefix that can't be cut.** With a marker of -1, that prefix turns into 0 pieces. Ask: "What does box 6 hold, and may you build on it?" Let them run `two-ways`.
- **Letting a piece start with zero.** Its value can still be a power of 5. Ask: "Is this piece written the way the statement asks?" Let them run `leading-zero-run`.
- **Accepting any multiple of 5.** Fifteen is a multiple of 5, but not a power of it. Ask what is left after dividing by 5 as often as possible. Let them run `ones-run`.
- **Returning the marker when no cut works.** Ask what the last box holds then. Let them run `trailing-zeros`.

## Prerequisites

- Reading a binary number, and cutting a piece out of a string.
- A function that calls itself on a smaller part of its input.
- A list where each value is built from earlier ones.

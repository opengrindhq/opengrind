## Pattern

Count the ways to cut a string by its last piece, building each count from the counts of shorter beginnings.

## Key insight

A piece has one digit or two. If the last digit is a code alone, every cut of the first `k - 1` digits can end with it. If the last pair is a code from 10 to 26, every cut of the first `k - 2` digits can end with it. Add the two. Only the two newest counts are ever read.

## Questions that lead there

1. Show `question`. How long can one piece be, and which pieces are codes?
2. Is 0 a piece? Is 07? Is 27?
3. Look at the first piece only. What is left after it, and what question do you ask about that?
4. Write that as a function that calls itself. Show `calls`, then step through it.
5. Which call is made twice? How much work does that waste on a long string?
6. Now look at the last piece instead. Show `last-piece`, one group at a time. What is left when you cover the last piece?
7. Why is no cut counted twice, and why is none missed?
8. So which two earlier counts does the count for the first `k` digits need?
9. What is the count for no digits at all, and why? Show `two-counts`, then step through it.
10. Which boxes does a step never read again? What does that let you keep?

## Traps

- **A pair that starts with zero.** Ask: "Is 06 a code? What does a check of at most 26 say about it?" Let them run `ten-six`.
- **A lone zero.** Ask: "Which letter is 0?" Let them run `trailing-ten`.
- **No cut at all.** Ask: "What should a zero with no 1 or 2 before it do to the count?" Let them run `zero-run`.

## Prerequisites

- Reading a string one character at a time, and turning two digits into a number.
- Counting by splitting into cases that don't overlap, and adding.
- A function that calls itself on a smaller part of its input.

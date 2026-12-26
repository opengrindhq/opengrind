## Pattern

Take bits off the end of a number with remainder and division by 2, and build a second number from them. Then compare the two numbers.

## Key insight

The bit taken first ends up at the front of the second number. So the second number is `n` read backwards, and one comparison of two numbers checks every bit.

## Questions that lead there

1. Show `question`. How would you check this row by hand?
2. How would you do that with text? What does it cost in memory?
3. Now without text. How do you get the last bit of a number, and how do you remove it?
4. What does doubling a number do to its bits? Where is there room for a new one?
5. Show `builds-back`, then step through it. Where does the first bit moved end up, and why?
6. When does the loop stop, and what does `backwards` hold then?
7. Why is it enough to compare the two numbers, and not each bit?
8. What happens to `backwards` if the first bit you move is a 0? Show `ends-in-zero`, then step through it. Why is the answer still right?
9. If the two ends match, are you done? Show `middle-differs`, then step through it.

## Traps

- **Checking only the ends.** Ask: "Which bits did you never look at?" Let them run `eleven`.
- **Checking the decimal digits.** Ask: "Which base does the question name?" Let them run `six`.
- **Always making 64 passes.** Ask: "How many bits does 3 have, and how many did you move?" Let them run `three`.
- **Comparing with what is left, not with n.** The loop has brought it down to 0. Ask: "What is left of the number when the loop ends?" Let them run `one`.

## Prerequisites

- The binary form of an integer.
- Remainder and whole-number division by 2.

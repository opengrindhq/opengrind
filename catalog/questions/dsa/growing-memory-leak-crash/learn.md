## Pattern

Simulation, which means following a process step by step, with the biggest step that still gives the same result. Here that step is a whole second, not a single bit.

## Key insight

All of a second's bits come from one stick, so one subtraction does the whole second. The need keeps growing, so even the largest sticks can't feed more than 92,681 seconds.

## Questions that lead there

1. Show `question`. Which stick gives the bit at second 1? Which one gives the bits at second 3?
2. Show `bit-by-bit`, then step through it. How many steps in a row use the same stick? When can that change?
3. How many steps could this take if both sticks hold about two billion bits?
4. What stays the same for every bit inside one second? What could you do with that?
5. Show `by-second`, then step through it. Before each step, ask which stick gives the bits.
6. At the last step, why is it enough to look at the fuller stick?
7. Show `staircase`, one part at a time. How many bits do four seconds need? How many would ten need?
8. So roughly how many seconds can the largest sticks last?
9. Show `tie-slip`, then step through it. Which step went wrong first, and what did it change later?

## Traps

- **Giving a tie to stick 2.** Ask who pays when the sticks are equal. Let them run `equal-sticks-trap`, where this leaves 1 and 2, not 2 and 1.
- **Stopping on an exact fit.** Ask whether a stick with 1 free bit can pay for second 1. Let them run `one-bit-stick-one`, where stopping early returns second 1, not 2.
- **Choosing the stick again for every bit.** Ask how many sticks one second may use. Let them run `example-1`, where this leaves 1 and 1, not 2 and 0.
- **Returning the last second that worked.** Ask which second the crash happens in. Let them run `both-empty`, where the answer is second 1, not 0.

## Prerequisites

- Loops, and comparing two numbers.
- Reading a rough count of steps from the size of the input.

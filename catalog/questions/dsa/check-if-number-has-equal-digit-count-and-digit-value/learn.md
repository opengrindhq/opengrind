## Pattern

Checking claims about how often each value appears: count everything in one pass, then compare each claim with its count.

## Key insight

Each digit read belongs to exactly one count, so one pass builds all ten counts together. After that, position `i` needs one comparison: the digit stored there against the count of the digit `i`.

## Questions that lead there

1. Show `question`. Position 0 holds 2. What does that say about the string, and is it true?
2. Position 3 holds 0. What does that say, and is it true?
3. How would you check one position with no cleverness at all? Show `count-again`, then step through it.
4. What is the same in every row of the grid?
5. When you read a 2, which counts does it change? So how many passes do you need to get them all?
6. How many different digits can there be, and what would you keep for each one?
7. Show `count-once`, then step through it. Why can't we check position 0 after reading only the first digit?
8. The counts are final. What do you compare for position `i`? Show `compare`, then step through it.
9. What if we skipped the positions that hold 0? Show `skipped-zero`, then step through it.

## Traps

- **Skipping a position that holds 0.** Ask: "What does a 0 say about its digit?" Let them run `zero-slot-trap`.
- **Comparing the count with the position.** The count must equal the digit stored at the position, not the position itself. Ask: "Which number in position 0 is the claim?" Let them run `example-1`.
- **Counting the stored digit.** Position 3 is about the digit 3, whatever is stored there. Let them run `example-1`.
- **Making one slot for each position.** A digit can be larger than every position. Ask: "Which slot does a 9 need?" Let them run `single-nine` in Python.

## Prerequisites

- Reading a string one character at a time, with its position.
- Turning a digit character into its number.
- An array used as a set of counts.

## Pattern

Simulation: go through the range, check each number's digits, and count the ones that pass.

## Key insight

Each digit has a fixed fate: it stays, it changes, or it can't turn. One digit that can't turn rules the whole number out. Otherwise, one digit that changes makes it good. So each number is settled by its own digits, and the answer is a plain count.

## Questions that lead there

1. Show `question`. Which digits stay the same after a turn? Which change? Which can't turn at all?
2. What does 21 turn into? Is it good? Show `three-numbers` at its first stage.
3. 23 has the same 2. What happens to its 3, and what does that do to the whole number? Show the second stage.
4. Every digit of 80 can turn. So why isn't it good? Show the last stage.
5. So which two questions must you ask about any number?
6. Do you need anything but the number's own digits to answer them?
7. How would you use that to count up to n? Show `scan`, then step through it. Before each step, ask what happens to the next number.
8. Of the numbers up to 39, which does the first question take away, and which does the second? Show `thirty-nine`, one stage at a time.
9. How many digits do you read in all when n is 10,000?

## Traps

- **Counting every number with a digit that changes.** Ask: "What does 23 read as after the turn?" Let them run `twenty-three-trap`.
- **Looking only at the last digit for a change.** Ask: "Which digit of 21 changes?" Let them run `twenty-one-trap`.
- **Counting numbers that turn into themselves.** Ask: "What does 11 read as after the turn?" Let them run `example-4`.
- **Stopping before n.** Ask: "Is n itself in the range?" Let them run `example-1`.

## Prerequisites

- Reading the digits of a number, as text or with division and remainder.
- Checking that all items pass one test and that at least one passes another.

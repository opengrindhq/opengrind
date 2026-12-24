## Pattern

A very small set of possible answers, each checked and counted in one pass.

## Key insight

The final number must show on every domino, so it is one of the two halves of the first domino. For each of those two numbers, count the turns the top row needs and the turns the bottom row needs. A domino that shows the number on neither half rules it out.

## Questions that lead there

1. Show `question`. What does one turn change, and what does it never change?
2. How many patterns of turns are there for `n` dominoes? Could you try them all?
3. Say the finished row is all 6. What must have been true of every domino before any turn?
4. Now look at one domino, the first. How many numbers can the finished row show? Show `two-numbers` at its start.
5. Checking 5, you meet a domino with 6 on both halves. What does that tell you? Step `two-numbers` up to that domino.
6. Checking 6, a domino has its 6 at the bottom. Which row needs it turned, and which doesn't?
7. What if both halves are 6? Step on, and read the two counts at each domino.
8. At the end you have two counts for 6. Which one is the answer, and why may you choose?
9. How many times is each domino read? What does that make the running time?

## Traps

- **Trying only the first top half.** Ask whether the first domino's bottom number could fill a row. Let them run `first-top-trap`.
- **Counting without checking.** Ask what a turn does to a domino that shows the number on neither half. Let them run `no-common-value`.
- **Counting turns for the top row only.** Ask whether the bottom row can need fewer. Let them run `bottom-row-cheaper`.
- **Charging a turn for a domino with the number on both halves.** Ask which row it is wrong for. Let them run `example-3`.

## Prerequisites

- Reading two lists at the same position.
- Counting the items of a list that meet a condition.

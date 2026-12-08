## Pattern

Counting distinct results over all contiguous runs, when the result is a bitwise combination that only ever grows as a run gets longer.

## Key insight

Adding an element to a run can only turn bits on. So the ORs of the runs that end at one position form a short chain of values, at most 31 for numbers below `2^30`. Keep only that chain at each position.

## Questions that lead there

1. How many runs are there in a list of 50,000 numbers? Can you check each one?
2. If you extend a run by one more number, can its OR go down? Can it lose a bit?
3. So how many different ORs can the runs ending at one position have, at most?
4. When the next number arrives, how do the runs ending at the previous position turn into the runs ending at this one?
5. Which runs start at this new number? Are they included?

## Traps

- **Only the runs that start at the left.** Ask: "Which starting points does your loop ever use?" Let them run `carry-trap`.
- **Only the runs that end at the right.** Ask: "Do the runs in the middle add any new values?" Let them run `bits-spread`.

## Prerequisites

- Bitwise OR and how bits combine.
- Sets for collecting distinct values.
- Reasoning about how a running value changes as elements are added.

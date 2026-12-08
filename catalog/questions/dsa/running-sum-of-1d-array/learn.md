## Pattern

Build a list of running totals by reusing the last total instead of starting over.

## Key insight

Each answer differs from the one before it by a single entry. So a single total, moved forward one step at a time, gives every answer. Nothing has to be summed twice.

## Questions that lead there

1. Write the answers for the first two entries by hand. How are they related?
2. How would you get the answer at position 500 if you had the answer at position 499?
3. How many additions does the start-again approach do in total for a list of length n?
4. Which number has to survive from one step to the next?
5. What should the total be after a negative entry?

## Traps

- **Recording before adding.** Ask: "Does the first answer include the first entry?" Let them run `single-entry`.
- **Resetting on a negative entry.** Ask: "Does a negative entry cancel the past or only lower it?" Let them run `mixed-signs`.
- **Summing from the start every time.** Ask how many additions a list of 1000 entries needs that way: about half a million, against 1000. The answers still match on `large-max`, so this one is about cost, not correctness.

## Prerequisites

- Loops over a list and keeping a running value.
- Addition of negative numbers.

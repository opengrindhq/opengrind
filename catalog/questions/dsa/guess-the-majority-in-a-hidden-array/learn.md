## Pattern

Compare every value with one reference value, using only a question that reveals how four values split, then count the matches.

## Key insight

A four-index query cannot say "these two are equal" directly. But two queries that share three indices and differ only by swapping one index do say it: if the swapped values are equal, the two answers match, and if they differ, the answers cannot match. One pass then counts the matches, and the count decides the majority.

## Questions that lead there

1. What does a query on four indices really measure, in terms of how many ones it contains?
2. If you swap one index for another, how much does that count change?
3. Can two different counts give the same query answer? What about counts one apart?
4. Once you know how many values match the first one, how do you decide which value is the majority?

## Traps

- **Treating a tie as a win.** Ask what should come back when the two values are equally common. Let them run `even-tie`.
- **Skipping the first few positions.** Ask what the queries say about index 1 compared with index 0. Let them run `skip-trap`.
- **Calling a single value a majority.** Ask what the count of matches is when every value is the same, and what the code should return then. Let them run `all-zero`.

## Prerequisites

- Counting with a loop and a tally.
- Reasoning about what a query result tells you about the values it covers.

## Pattern

Items are joined in pairs, joins chain, and the question is how many separate groups they make. Compare every pair, and merge the groups of each joined pair with union-find.

## Key insight

A join either merges two groups, which leaves one fewer, or finds both rows already together, which changes nothing. So start the count at `n` and lower it only when the two rows have different roots.

## Questions that lead there

1. Show `question`. Which values do the first two rows share, and is that enough to join them?
2. Rows 0 and 3 share only one value. Can they still be in one group?
3. Starting from one row, how would you collect its whole group? Show `walk`, then step through it.
4. In `walk`, which row brought in row 3? What does the number of walks tell you?
5. Row 4 holds 60 twice. Why doesn't that join it to row 3?
6. How many checks does it take to compare two rows of 100 values, one value at a time? What could you build from each row first to make that quicker?
7. Now look at each pair once. Start with every row in a group of its own. What does a join do to the number of groups? Show `join`, then step through it.
8. In `join`, rows 1 and 2 join. Why is no arrow added, and why does the count stay the same?
9. Why does the arrow go from root to root, and not from row to row?

## Traps

- **Counting a repeated value more than once.** Ask: "How many different values do these rows share?" Let them run `repeats-do-not-count`.
- **Taking one away for every joined pair.** Ask what a join does when both rows are already together. Let them run `same-value-rows`, which gives 0 this way.
- **Comparing only neighbouring rows.** Ask: "What if two rows that join are far apart?" Let them run `example-1`.
- **Missing the chains.** Collecting only the rows joined to the first one leaves rows out. Let them run `chain-of-pairs`.
- **Asking for more than `k` shared values.** Exactly `k` is enough. Let them run `two-rows-same`.

## Prerequisites

- Sets, and counting what two sets share.
- Going through every pair with two loops.
- Following a chain of references until it stops.

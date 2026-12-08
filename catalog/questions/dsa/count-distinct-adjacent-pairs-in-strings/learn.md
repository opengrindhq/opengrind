## Pattern

Collect items into a set of seen keys, then report the size of the set. Here the keys are two-letter pieces of a string.

## Key insight

Each string has one pair per position except the last. The answer for a string is how many distinct pairs those positions produce. Repeats add nothing, and each string starts with an empty set, so nothing carries over from the string before it.

## Questions that lead there

1. How many neighbouring pairs does a string of length n have?
2. Which of those pairs can be the same as an earlier one?
3. If you only needed to know whether a pair had been seen, what would you store?
4. What should you do with that store when the next string starts?
5. What is the answer for a string once every pair has gone through the store?

## Traps

- **Counting every position.** Ask how many of those pairs are different. Let them run `all-same-pair`.
- **Forgetting to reset between strings.** Ask what should happen to the pairs from the last string. Let them run `mixed-batch`.
- **Skipping repeated letters.** Ask whether a pair of two equal letters is still a two-letter substring. Let them run `all-same-pair`.

## Prerequisites

- Strings and indexing by position.
- Sets and their size.

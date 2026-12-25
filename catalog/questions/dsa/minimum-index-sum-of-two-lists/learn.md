## Pattern

Store where each item sits in one list, then walk the other list and look each item up.

## Key insight

A string of `list2` matches at most one string of `list1`. A table from string to position finds that match in one lookup, so one walk over `list2` sees every index sum.

## Questions that lead there

1. Show `question`. Which strings are in both lists, and what does each one's index sum come to?
2. How would you find the answer with no cleverness at all? Show `every-pair`, then step through it.
3. How many comparisons is that for two lists of 1,000 strings? How many of them can be matches?
4. Take one string of `list2`, say milk. How many strings of `list1` can it match?
5. What would you need to have stored to find that match without scanning `list1`?
6. Show `lookup`, then step through it. What does one lookup rule out?
7. When milk has a smaller sum than rice, what happens to rice?
8. When tea has the same sum as milk, what changes, and what stays?
9. Why can we be sure of the answer only after the walk has seen every common string that could still win?

## Traps

- **Dropping a tie.** Ask: "If two strings have the same smallest sum, should both come back?" Let them run `three-way-tie`.
- **Stopping at the first match.** Ask: "Can a string later in the second list still have a smaller sum?" Let them run `best-inside`.
- **Not clearing the answer.** When a smaller sum turns up, ask what should happen to the strings already kept. Let them run `best-inside`.
- **Reading position 0 as missing.** Ask: "What does your lookup give for the first string of the first list?" Let them run `best-at-ends`.

## Prerequisites

- Lists, positions counted from 0, and a single pass.
- Storing a value under a key and looking it up, and what a lookup costs.

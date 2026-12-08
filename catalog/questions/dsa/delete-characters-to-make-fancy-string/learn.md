## Pattern

Build a new string from left to right, deciding each letter by a short look back at what is already kept.

## Key insight

Only the last two kept letters matter. A letter can join the answer unless the two before it are already equal to it, so the choice is local and never needs to be undone.

## Questions that lead there

1. What is the longest run of equal letters the answer may contain?
2. Which letters decide whether the next letter is allowed?
3. Do you need the whole answer to decide, or only its end?
4. What happens to a run of five equal letters?

## Traps

- **Allowing three in a row.** Ask: "Is a run of three fancy?" Let them run `exact-triple`.
- **Dropping every repeat.** Ask whether a pair of equal letters breaks the rule. Let them run `double-pairs`.

## Prerequisites

- Walking a string and building a result as you go.
- Comparing a letter with the ones just before it.

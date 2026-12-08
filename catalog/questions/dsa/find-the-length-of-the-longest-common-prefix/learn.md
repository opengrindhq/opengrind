## Pattern

Store the prefixes of one list in a lookup table, then check each number from the other list against it.

## Key insight

A prefix of a number is itself a whole number. So every prefix of every number in arr1 fits in one table. Each number in arr2 then needs at most nine lookups, one for each length of its prefix.

## Questions that lead there

1. How many pairs are there when each list has 50,000 numbers? How long would it take to compare them all?
2. A common prefix has to be a prefix of an arr2 number. Could you check each arr2 number against something built once from arr1?
3. If you could store one collection built from arr1, what would it hold, and how would you check an arr2 number against it?
4. For one arr2 number, which of its prefixes should you check first? Why does that order save work?
5. How many digits can a number have here? What does that say about the cost of checking one number?

## Traps

- **Forgetting one-digit prefixes.** Ask: "Can the common prefix be a single digit? What do 7 and 71 share?" Let them run `lone-digit-prefix`.
- **Checking only whole numbers.** Ask: "What if the arr2 number is longer than the arr1 number?" Let them run `whole-match-trap`.
- **Stopping at the first pair that matches.** Ask: "Is the first pair you find always the one with the longest prefix?" Let them run `first-pair-trap`.

## Prerequisites

- Hash sets and fast membership checks.
- Taking digits off a number by dividing by ten.

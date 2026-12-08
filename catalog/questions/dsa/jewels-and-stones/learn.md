## Pattern

Prepare a lookup table once, from the small input, so that each item from the large input is a quick check.

## Key insight

Each stone needs one question: is this letter a jewel? Asking that by searching the jewels text repeats the same work for every stone. Collecting the jewels into a set first makes each question a single lookup.

## Questions that lead there

1. How many character comparisons does one search of the jewels text cost?
2. How many times is that search repeated, and does the jewels text change between searches?
3. What could you build once, before the stones, so that each question is quick?
4. Does a stone that repeats an earlier stone count again?
5. Are a capital A and a lower-case a the same stone type here?
6. What should the lookup collection hold, and what should you count?

## Traps

- **Lower-casing both strings.** Ask whether the statement treats capitals and small letters as one type. Let them run `case-trap`.
- **Counting kinds instead of stones.** Ask what happens to two stones of the same type. Let them run `count-not-kinds`.

## Prerequisites

- Strings as sequences of letters.
- Sets, and checking whether a value is in one.

## Pattern

Compare letters by where they repeat, not by their names. Two strings have the same shape when their repeats line up.

## Key insight

A renaming keeps which positions share a letter, and it never merges two letters. A word matches only when that holds in both directions at every position.

## Questions that lead there

1. What does a renaming keep the same, and what can it never do?
2. If two positions hold the same pattern letter, what must be true of the word letters there?
3. If two positions hold different pattern letters, what must be true of their word letters?
4. Can one pass over a word check all of this if you remember what each letter has been paired with?
5. What could go wrong if you only remembered one direction of those pairs?

## Traps

- **Checking one direction only.** Ask: "Can two pattern letters share one word letter?" Let them run `shared-target-trap`.
- **Comparing counts of letters.** Ask: "Do the repeats have to sit in the same places?" Let them run `distinct-count-trap`.
- **Refusing a letter the second time.** Ask: "Should a repeated pattern letter be allowed to meet the same letter again?" Let them run `strict-repeat-trap`.

## Prerequisites

- Hash maps (dictionaries) and walking two strings together.
- Keeping one consistent record while scanning.

## Pattern

A counting pass, then an ordered scan. Count first, then decide by position.

## Key insight

Whether a letter repeats is a fact about the whole string. Which repeated letter wins is a fact about where its first copy sits. Once every letter's total is known, a left-to-right scan takes the first winner it meets.

## Questions that lead there

1. In `dzcczd`, which letter repeats sooner? Does that letter win?
2. What single fact decides between two letters that both repeat?
3. Can you know a letter repeats before you have seen the whole string?
4. Once you know which letters repeat, how would you find the winner in one more pass?

## Traps

- **Returning the letter that repeats soonest.** Ask which copy the position in the answer refers to. Let them run `soonest-repeat-trap`.
- **Checking only neighbours.** Ask whether repeated letters must sit side by side. Let them run `abab-trap`.
- **Reading the first letter of an empty string.** Ask what happens with no letters at all. Let them run `empty-string`.

## Prerequisites

- Counting with an array or a dictionary.
- Scanning a string from left to right.

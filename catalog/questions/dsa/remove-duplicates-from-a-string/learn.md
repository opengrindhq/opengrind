## Pattern

Keeping the first time each item shows up, in a single pass, using a record of what was already seen.

## Key insight

Whether a letter should stay depends only on whether it came before. A record of the letters kept so far answers that question in constant time, so there is no need to look back over the string.

## Questions that lead there

1. For one letter at one position, what do you have to check to decide whether to keep it?
2. How much of the string does each check read, and what happens to the total as the string grows?
3. What could you store as you walk, so that the check is quick?
4. Which copy of a repeated letter should the answer keep, and how does your order of walking decide that?

## Traps

- **Keeping the last copy.** Ask which copy of a letter the question keeps. Let them run `mirror`.
- **Checking only the letter before.** Ask whether repeats must be next to each other. Let them run `repeated-block`.
- **Scanning back over the string.** Ask how long the check takes when a letter's first copy is far back. Let them run `two-blocks`.

## Prerequisites

- Strings as sequences of characters, and walking them in order.
- Sets or boolean arrays for membership checks.
- Why a check that reads the whole earlier part of a string gets slow.

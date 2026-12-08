## Pattern

Count first, then test one change per kind of item, not one per position.

## Key insight

Removing one copy of a letter changes only that letter's count. So you only need to test each letter once, and a letter that has dropped to zero is no longer part of the check.

## Questions that lead there

1. How many times does the brute force try a removal, and how much work is each try?
2. When you remove a letter, which counts change?
3. Do all the copies of one letter behave the same way?
4. How many distinct letters can there be?
5. What should happen to a letter whose last copy is gone?

## Traps

- **Removing from the most frequent letter.** Ask: "Is the most frequent letter always the one to drop?" Let them run `most-frequent-trap`.
- **Treating an equal word as balanced.** Ask what happens to the counts after one removal. Let them run `already-equal-trap`.

## Prerequisites

- Counting items with a map or an array of 26 counters.
- Reading a problem's wording closely, especially "exactly one" and "still present".

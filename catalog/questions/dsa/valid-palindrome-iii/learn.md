## Pattern

Measure the cost of a palindrome by what it keeps. Build the answer for each inner stretch from the stretches inside it.

## Key insight

Removing characters costs one each, so the cheapest way is to keep the longest subsequence that reads the same both ways. Each stretch of the string is either an outer match, which adds two to the stretch inside it, or it drops one end and takes the better of the two shorter stretches.

## Questions that lead there

1. If the two outer letters match, which letters can you keep for free?
2. If they differ, what must happen to at least one of them?
3. What is the most you can keep from the string with one end dropped? Is that a smaller stretch?
4. Does your answer for the whole string depend on the answers for shorter stretches?
5. How many characters can you remove, if you keep the longest such subsequence?

## Traps

- **Dropping the left end on every mismatch.** Ask: "Could you drop the right letter instead, and get a shorter removal?" Let them run `left-drop-trap`.
- **Counting mismatched end pairs.** Ask: "How many letters must go from abc, if each mismatch costs one?" Let them run `count-mismatches-trap`.
- **Using a strict budget check.** Needing exactly the whole budget is still allowed. Let them run `abc-two`.

## Prerequisites

- Subsequences versus substrings.
- Filling a table from smaller stretches to larger ones.

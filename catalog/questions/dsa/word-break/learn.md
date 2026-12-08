## Pattern

Deciding whether a string can be cut into pieces taken from a set, where each cut depends on earlier cuts.

## Key insight

Whether a prefix can be cut depends only on shorter prefixes. So each prefix only needs to be worked out once, from left to right.

## Questions that lead there

1. If you knew the answer for every shorter prefix, how would you decide the next one?
2. Does the first piece you pick ever change what the rest of the string needs?
3. How many different ways can a long string of one letter be cut?
4. How far back do you need to look from an end position?
5. What should the answer be for the empty prefix?

## Traps

- **Taking the longest word first.** Ask what the word abc takes away from the string. Let them run `longest-first-trap`.
- **Taking the shortest word first.** Ask whether a short word can block a longer one that covers more. Let them run `shortest-first-trap`.
- **Using each word once.** Ask whether the statement limits how often a word can be used. Let them run `reuse-same-word`.
- **Searching with no memory.** Ask how many ways 299 letters a and a b at the end can be cut. Let them run `exponential-trap`.

## Prerequisites

- Substrings and index arithmetic.
- Recursion, and why repeated work costs time.

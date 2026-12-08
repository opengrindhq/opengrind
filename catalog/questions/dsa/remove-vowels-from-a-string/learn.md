## Pattern

One pass over a sequence that keeps some items and drops others, preserving order.

## Key insight

Each character's fate depends only on the character itself, so there is nothing to compare against and nothing to undo. Read left to right, keep what passes, and the order of the rest comes out right by itself.

## Questions that lead there

1. Does the decision for one character depend on any other character?
2. What set of characters should be removed?
3. Does letter case change which characters belong to that set?
4. If you walk the string once, what do you need to write down for each character?
5. Where should the kept characters go in the answer?

## Traps

- **Only lowercase vowels.** Ask whether the rule mentions case. Let them run `mixed-case-trap`.
- **Dropping spaces.** Ask what a space is in the answer. Let them run `vowel-spaces-trap`.
- **Treating y as a vowel.** Ask which five letters the statement names. Let them run `y-not-vowel`.
- **Empty result.** When every character goes, the answer is empty, not an error. Let them run `vowel-run`.

## Prerequisites

- Looping over the characters of a string.
- Building a string piece by piece, or a list that is joined at the end.

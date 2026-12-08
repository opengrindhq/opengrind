## Pattern

Walk two strings together, one index in each, and let the first mismatch decide where the one edit goes.

## Key insight

Before the first mismatch both strings agree, so the single edit (if there is one) has to be at that mismatch. Only the rest of the strings needs a check, and only one character is skipped on the side that changed.

## Questions that lead there

1. Which pairs of lengths can ever be one edit apart?
2. Suppose the strings agree for a while and then differ. Where can the one edit be?
3. After the first difference, what does an insertion leave behind? What does a replacement leave behind?
4. How many characters do you still have to compare after that point?

## Traps

- **Only checking replacements.** Ask what a deletion does to the lengths. Let them run `typical-delete-middle`.
- **Never checking the rest.** Ask what still has to match after the first mismatch. Let them run `trap-swapped-ends`.
- **Ignoring the length gap.** Ask what two extra characters do to the count of edits. Let them run `trap-length-gap-two`.
- **Case matters.** Ask whether an uppercase letter and its lowercase form are the same character. Let them run `trap-case-only`.
- **Equal strings.** Ask whether zero edits counts as one. Let them run `edge-one-char-same`.

## Prerequisites

- Indexing into strings and comparing characters at the same index.
- Reasoning about what one edit can change about two strings' lengths.

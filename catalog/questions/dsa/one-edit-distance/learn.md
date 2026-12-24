## Pattern

Two pointers in the same direction: one index in each string, and one skip at the first place they differ.

## Key insight

If one edit works at all, it works at the first place where the strings differ. So skip one letter there and check that the rest matches. In the longer string only when the lengths differ, in both when they match.

## Questions that lead there

1. Show `question`. Which edit turns `cold` into `could`?
2. One edit changes the length by how much? So which pairs of lengths can we refuse at once?
3. Inserting a letter into `cold` gives `could`. What is the same edit, seen from `could`?
4. How would you find the letter to drop with no cleverness at all? Show `every-drop`, then step through it.
5. How many letters might that read for two strings of 10,000 characters?
6. Compare the strings from the front. Where do they first differ? Show `one-place-left` up to the first place that differs.
7. If you drop a letter after that place, what still faces the `l`? Now show the later rows crossed out.
8. What if you drop an earlier letter? Step to the one row left.
9. So what is left to compare? Show `skip-one`, then step through it.
10. What changes when the lengths are equal? Show `skip-both`.
11. Is finding the first difference enough to say yes? Show `second-difference`.
12. What if the walk ends and no place differed? Show `runs-out`. What if nothing is left over either?

## Traps

- **Never checking the rest.** Ask what still has to match after the first difference. Let them run `trap-swapped-ends`.
- **Skipping in both strings when the lengths differ.** Ask which string has the extra letter. Let them run `typical-delete-middle`.
- **Only adding to the first string, never deleting from it.** Ask what to do when the first string is the longer one. Let them run `typical-delete-middle`.
- **Ignoring the length gap.** Ask what two extra characters do to the count of edits. Let them run `trap-length-gap-two`.
- **Saying yes to equal strings.** Ask whether zero edits counts as one. Let them run `edge-one-char-same`.
- **Treating C and c as the same.** Ask whether they are the same character. Let them run `trap-case-only`.

## Prerequisites

- Reading a string by index.
- What an insert, a delete and a replacement each do to a string's length.

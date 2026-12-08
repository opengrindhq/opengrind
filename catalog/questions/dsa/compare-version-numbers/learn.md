## Pattern

Read two strings in step, one unit at a time, and decide at the first unit that differs.

## Key insight

Each revision is a number, not text, so compare numbers. A revision that is missing from the shorter version counts as zero, so the longer version only wins on a non-zero revision.

## Questions that lead there

1. Are the revisions in these strings numbers or words? What is 10 compared with 9?
2. What should a missing revision count as?
3. Do you need to build lists of numbers to answer, or can you read each number from the string?
4. Where should each position be after you read one revision?

## Traps

- **Comparing revisions as text.** Ask whether 10 comes before 9 as text, and whether it is smaller as a number. Let them run `trap-nine-ten`.
- **Comparing lists without padding.** Ask whether 1.0.0 and 1 are the same version. Let them run `trap-trailing-zero`.
- **Stopping at the shorter version.** Ask what happens to the rest of the longer version. Let them run `shorter-smaller`.

## Prerequisites

- Reading a string one character at a time.
- Comparing numbers, including ones with leading zeros.

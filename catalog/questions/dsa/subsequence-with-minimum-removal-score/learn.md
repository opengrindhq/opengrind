## Pattern

Match prefixes from the front and suffixes from the back, then use two pointers that both move forward to find the smallest gap between them.

## Key insight

As the kept prefix grows, it ends later in `s`. A suffix that started too early for the shorter prefix is too early for the longer one too, so the start of the kept suffix never moves back.

## Questions that lead there

1. Show `question`. If the first and last deleted letters are fixed, does deleting the ones between them cost anything more?
2. So what shape does the deleted part have, and what stays of `t`?
3. Keep the first few letters of `t`. Should they match early in `s` or late? Show `front-reach`, then step through it.
4. Now keep the last few letters. Early or late? Show `back-reach`, then step through it.
5. You have both lists. What single comparison says that a prefix and a suffix fit together?
6. For one prefix, which suffix start gives the smallest score? Show `scan`, then step through it.
7. Look at the crossed cells in the finished grid. What does each row repeat from the row above?
8. The prefix gets one letter longer. Can a suffix that was too early start to fit?
9. So where should the scan for the next prefix begin? Show `slide`, then step through it.
10. How many steps can the two ends of the gap take in all?

## Traps

- **Keeping the longest prefix and deleting the rest.** Ask what happens when the first letter of `t` is missing from `s`. Let them run `trap-keep-the-tail`.
- **Letting the prefix and the suffix use the same letter of s.** Ask whether the suffix may start exactly where the prefix ends. Let them run `all-same-letters`.
- **Letting b fall behind a.** Ask what the gap means when a letter of `t` is in both kept parts. Let them run `spare-letter`.
- **Counting the deleted letters.** Ask what a kept letter between two deleted ones does to the score. Let them run `tail-sweep`.
- **Treating a suffix that can't fit as one that can.** Ask what the list should hold for it. Let them run `single-miss`.

## Prerequisites

- Checking whether one string is a subsequence of another with one pass.
- Scanning a string from either end.

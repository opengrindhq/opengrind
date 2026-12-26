## Pattern

Show that only a few candidates can win, then test each one against all the others.

## Key insight

If another entry can make an entry, it can also make every string that entry makes. So the longest uncommon string can always be a whole entry, and only whole entries need testing.

## Questions that lead there

1. Show `question`. Name a string that `bird` can make and the other two can't.
2. How would you find the longest one with no cleverness at all? Show `every-string`, then step through it.
3. Which string won? How does the number of strings grow when an entry gets one letter longer?
4. `gate` can make `ate`. What does that say about the strings `ate` makes? Show `whole-entry`, one stage at a time.
5. So which strings do you need to test?
6. How do you find out whether `bab` can make `aba`? Show `letter-by-letter`, then step through it.
7. Which entries do you test against which, and what do you keep? Show `keep-longest`.
8. What if two entries are equal? Show `ruled-out`, then step through it.
9. What if you looked for each entry in one piece? Show `one-piece`, then step through it.

## Traps

- **Counting only how often an entry appears.** An entry that appears once can still be made by a longer one. `duplicate-hides` returns 3 instead of -1.
- **Looking for the entry in one piece.** Letters may be skipped. `gap-not-substring` returns 2 instead of -1.
- **Skipping every equal entry.** Only the entry's own position is skipped, because a copy counts as another entry. `two-equal` returns 1 instead of -1.
- **Asking an entry about itself.** Every entry can make itself, so nothing survives. `two-distinct` returns -1 instead of 1.

## Prerequisites

- What a subsequence is: letters kept in order, not necessarily side by side.
- Going through a string once, from left to right.

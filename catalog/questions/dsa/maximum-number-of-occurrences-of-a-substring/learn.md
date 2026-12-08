## Pattern

A window that slides along a string, with a count of the pieces it sees. The window length is fixed, so the work for each start is small.

## Key insight

A longer piece that qualifies always begins with a shorter piece that also qualifies. Every start of the long piece is a start of the short one, so the short piece occurs at least as often. Only the smallest allowed length needs checking.

## Questions that lead there

1. How many different letters does a piece of length 2 have at most? And at least?
2. If a piece of length 5 qualifies, what is its first two letters like?
3. Which occurs more often, the first two letters of that piece, or the whole piece?
4. So which length can you check to find the best piece?
5. How many starting places does a window of that length have in the string?

## Traps

- **Exactly at the limit.** Ask whether a piece with exactly `max_letters` letters is allowed. Let them run `strict-cap`.
- **Longest is best.** Ask whether a longer piece can ever occur more times than a shorter one. Let them run `shorter-size-wins`.
- **Overlaps.** Ask how many times bb appears in bbb, counting every start. Let them run `overlap-run`.
- **Every length.** Ask how many passes over the string checking every length takes. Let them run `alphabet-repeat` and compare the work with one length.

## Prerequisites

- Sliding windows over a string.
- Counting with a map or a dictionary.
- Counting distinct letters with a small table.

## Pattern

Two pointers from both ends. An equal pair is settled, and when the ends differ there is only one merge to make.

## Key insight

A merge only adds, so an end can stay or grow but never shrink. When the two ends differ, the smaller end cannot stay as it is. It has one neighbour, so every plan that works makes that merge. When the ends are equal, settle both with no merge.

## Questions that lead there

1. Show `question`. What must be true of the first and last values of a palindrome?
2. How many plans are there, if each gap between two neighbours is either merged away or kept?
3. Show `forced-merge` up to the two ends. Can a merge ever make an end smaller?
4. So which of the two ends cannot stay as it is? Does that depend on what happens to the other one?
5. How many neighbours does an end have? Now show the rest of `forced-merge`.
6. If the ends are already equal, could merging them further in ever save a merge?
7. Show `ends-in`, then step through it. Before each step, which end will change?
8. At the last step one value is left in the middle. Does it need a partner?
9. What if the left end always merged when the ends differ? Show `always-left`, then step through it.
10. How many steps can the walk take for `n` values?

## Traps

- **Always merging the left end.** Ask: "When the ends differ, which one cannot stay?" Let them run `trap-left`.
- **Counting an equal pair as a merge.** Ask: "Which two neighbours were merged here?" Let them run `pair-equal`.
- **Keeping sums in 32 bits.** Ask how large a sum can get. The tests do not catch this one, not even `overflow`: its sums pass 32 bits, but the count still comes out right. Give them `[1000000000, 1000000000, 1000000000, 1, 1000000000, 1000000000, 1000000000, 1]`. The answer is 6, and sums that wrap around at 32 bits give 7.

## Prerequisites

- Reading an array by position from both ends.
- Saying why a step is safe before taking it.

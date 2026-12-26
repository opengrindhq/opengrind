## Pattern

Intervals: one pass over a sorted list, comparing each interval with one fixed range.

## Key insight

What stays of an interval lies before the removed range or after it. So each interval leaves at most two pieces, and one comparison finds each of them.

## Questions that lead there

1. Show `question`. Which black bars does the red bar overlap, and what stays of each?
2. How would you do it with no cleverness at all, in steps of length 1? How many steps could one interval need?
3. Show `split`, but only its first stage. Where can a part of the black bar survive? Is there a third place?
4. When is there a left piece? Which two places could it end at, and which one comes first?
5. When is there a right piece, and where does it start? Step through the rest of `split`.
6. Show `walk`. Before each step, which pieces will the interval leave?
7. What happens to both checks when the interval lies inside the removed range?
8. If the removed range only touches an interval at one point, is anything cut?
9. A shortcut: drop every interval that overlaps. Show `drop-whole` and step through it. What does it lose?
10. Do the pieces come out in order without sorting? Why?

## Traps

- **Dropping an interval whole.** Ask: "Does an interval that overlaps the removed range have anything outside it?" Let them run `cut-many-from-ends`, then show the picture of the wrong rule.
- **Stopping after the left piece.** Ask whether one interval can leave two pieces. Let them run `single-interval-inside`.
- **Keeping a piece of length zero.** With `<=` in place of `<`, equal ends give a piece that starts and ends at the same number. Let them run `exact-cover`.
- **Forgetting the interval's own end.** Ask where the left piece ends when the whole interval lies before the removed range. Let them run `single-interval-apart`.

## Prerequisites

- The smaller and the larger of two numbers, with min and max.
- Reading a list of pairs in one loop.

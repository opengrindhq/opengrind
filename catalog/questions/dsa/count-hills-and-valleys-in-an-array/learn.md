## Pattern

Merge runs of equal neighbours, then compare each entry with the one on either side.

## Key insight

A group of equal neighbours counts once, so one entry can stand for it. With the copies gone, the nearest different value on each side is the entry next door.

## Questions that lead there

1. Show `question`. Which columns are hills, and which are valleys?
2. For a hill with a sharp top, which two values do you compare it with?
3. Will that check find every hill? Show `beside-only`, then step through it.
4. Why was neither 4 counted, when together they are a hill?
5. If each 4 looked past its copy, what would it find? How many times would the hill count?
6. How many entries does a group need? Show `one-entry-each`, then step through it.
7. When is a value a copy, and when does it start a new group?
8. In the new list, where is the nearest different value on each side?
9. So what makes an entry a hill, a valley, or neither? Show `judge-each`, then step through it.
10. Why do the first and last entries never count?
11. Could you do it without the second list? Which values would you need to remember?

## Traps

- **Comparing only with direct neighbours.** A flat hill is missed, so it returns 0 where the answer is 1. Let them run `flat-run-hill`.
- **Counting every position of a group.** Looking past the copies from each position finds the same hill three times. Ask how many hills they would point at in the drawing, then let them run `flat-run-hill`.
- **Removing every repeat, not only the ones side by side.** Low and high values take turns here, and only two entries would be left. Let them run `zigzag`.
- **Starting the check at the first entry.** It has nothing on its left. In Python, position minus one reads the last entry instead, so a plain climb counts a valley. Let them run `three-up`.

## Prerequisites

- Arrays and a single pass over them.
- Reading the last item of a growing list.

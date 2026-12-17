## Pattern

A sliding window with counts. It grows on the right until it works, then shrinks on the left for as long as it still works.

## Key insight

When a piece works, its counts are still good. A count below zero means a spare copy, so the left letter can go and the window still works. When the left letter has none to spare, the window is the shortest for this right end. Both ends only move forward.

## Questions that lead there

1. Show `question`. What must a piece of `s` hold to work, and how many copies of each letter?
2. How would you find the shortest piece with no cleverness at all? Show `every-start`, then step through it. Why can each walk stop at the first piece that works?
3. Look at two walks in a row. Which letters does the second one read again?
4. When a piece works, what would you need to know to drop its left letter safely?
5. Show `counts`, then step through it. What do a count above zero, at zero and below zero each say about the window?
6. Step to the end of `counts`. Why can two letters go in a row, and why does the window stop at the next one?
7. Show `window`, then step through it. Why does a window that lacks a letter settle every shorter piece inside it?
8. When the window works, why is its start finished? Can the left end ever need to come back?
9. What if the right end reaches the end of `s` and a letter is still missing? Show `too-few`, then step through it.
10. How many times can each letter of `s` come in, and go out? What does that say about the total work?

## Traps

- **Presence instead of counts.** Ask: "If t has two a's, how many a's must the piece hold?" Let them run `need-two-copies`.
- **Shrinking one step only.** Ask: "The left end moved past one spare letter. Is the next one spare too?" Let them run `spare-letters-at-left`.
- **Replacing the best on a tie.** Ask: "Two pieces are equally short. Which one do we return?" Let them run `leftmost-tie`.
- **Ignoring case.** Ask: "Are a and A the same letter here?" Let them run `case-matters`.

## Prerequisites

- Two positions that move along a string in one direction.
- Counting letters with a map or an array.
- Adding up the work of a whole pass, not one step.

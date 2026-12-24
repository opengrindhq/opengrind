## Pattern

Greedy: count each problem on its own, then spend a fixed budget of deletions on the cheapest savings first.

## Key insight

A stretch of equal characters needs one replacement for every full three in it. A forced deletion saves one only when it reaches the last of those replaced characters. That takes one, two or three deletions, depending on the length's remainder by three. Every saving is worth the same, so the cheapest go first.

## Questions that lead there

1. Show `question`. Which rules does this password break? How few edits can fix them all?
2. Can one replacement break a stretch and add a missing kind? So do we add the two counts, or take the larger?
3. How many replacements does a stretch of five need, and a stretch of six? Show `every-third`, then step through it.
4. What changes when the password has fewer than six characters? Can an insertion break a stretch?
5. What changes when it has more than twenty? Which edits are now forced?
6. Look at the tinted cells of `every-third`. How many deletions save a replacement in the stretch of six? In the stretch of four? In the stretch of five?
7. With only a few deletions to spend, which stretch would you pay for first, and why? Show `spend`, then step through it.
8. Would cutting the longest stretch do as well? Show `longest-first`, then step through it.
9. After a stretch has given its first saving, what does the next one cost?

## Traps

- **Skipping the kinds.** A password can have a good length and no stretches, and still lack a kind. Let them run `no-kinds-no-repeats`.
- **Adding the two counts.** A replacement can break a stretch and add a missing kind. Let them run `ten-lowercase`.
- **Counting every deletion as a saving.** A stretch of five needs three deletions before it saves a replacement. Let them run `long-run-costly`.
- **Cutting the longest stretch.** The shorter stretch may be the cheaper one. Let them run `delete-order`.
- **Counting only the insertions for a short password.** One insertion makes five equal letters long enough, but two kinds are missing. Let them run `short-needs-replace`.

## Prerequisites

- Scanning a string for stretches of equal characters.
- Division by three and its remainder.
- Saying why a greedy choice is safe, at least informally.

## Pattern

A window that slides along the text, growing at the right and shrinking at the left, with counts of what it holds.

## Key insight

Once the window holds every needed letter, moving its left end forward is safe as long as it still holds them all. So each window is judged the moment it is complete, and each end only moves forward, which keeps the total work to one pass each.

## Questions that lead there

1. Take s = pivotal and t = tal. Where does the first complete piece end?
2. From that piece, which letters can you drop from the left without losing any?
3. How many times does each position of s enter the window? Leave it?
4. If t needs two copies of a letter, what has to be true of the counts, not just whether the letter is there?
5. Do upper and lower case letters share a count?

## Traps

- **Presence instead of counts.** Ask: "If t has two a's, how many a's must the piece hold?" Let them run `need-two-copies`.
- **Shrinking one step only.** Ask: "The left end is on a spare letter. Should it stop there?" Let them run `spare-letters-at-left`.
- **Ignoring case.** Ask: "Are a and A the same letter here?" Let them run `case-matters`.

## Prerequisites

- Two pointers that move in one direction.
- Counting with a map or an array.
- Reasoning about the total work across a whole pass.

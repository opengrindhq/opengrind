## Pattern

Counting the copies of each letter in one pass, and stopping as soon as one count is high enough.

## Key insight

A piece that sits inside both others puts its letters in all three pieces, so any one of them has three copies. Three copies are also enough: cut just before and just after the second one, and that single letter is the middle piece.

## Questions that lead there

1. Show `question`. Which piece is inside both of the others? Could it have been the front or the middle?
2. How would you decide with no cleverness at all? Show `every-split`, then step through it.
3. How many cuts is that for 100,000 letters?
4. Take any cut that works, and one letter of the shared piece. Which pieces hold that letter?
5. What if a letter has only two copies? Show `two-copies`, then step through it. Why does every line have a cross at every step?
6. Now a letter has three copies. Where would you cut? Which copy becomes a piece of its own?
7. So what is enough to know about each letter?
8. Show `count-copies`, then step through it. When can we stop reading?
9. Must the copies sit side by side? Show `side-by-side`, then step through it.
10. What does the code return for a string of two letters, and does it need a special case?

## Traps

- **Two copies are enough.** Ask: "Which piece goes without the letter?" Let them run `abab-pairs`.
- **The copies must touch.** Ask: "What happens to the letters between the copies?" Let them run `abaca-spread`.

## Prerequisites

- Reading a string one letter at a time.
- What a substring is.
- Keeping a count for each letter, in an array or a hash map.

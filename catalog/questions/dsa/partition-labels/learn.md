## Pattern

Each letter defines a span from its first copy to its last. Merge the spans as you walk, and cut where a merged span ends.

## Key insight

A piece can end at position `i` exactly when no letter at or before `i` has a copy after `i`. Knowing each letter's last position lets you check that as you walk: keep the furthest last position seen so far, and cut when the walk reaches it. Every cut is forced, so the greedy choice of cutting as early as possible gives the most pieces.

## Questions that lead there

1. For one letter, what range of the string must its pieces cover?
2. If the first letter's copies all sit in one piece, what else might have to join it?
3. How can you find the last copy of a letter without scanning the string each time?
4. As you walk, what single number tells you whether the current piece can end here?
5. Why is it never wrong to cut at the first place where you can?
6. What happens to the piece if the letter you are standing on comes back much later?

## Traps

- **Looking only at the first letter of a piece.** Ask: "What else has to fit inside this piece?" Let them run `first-letter-trap`.
- **Cutting at a letter that never comes back.** Ask: "The b ends here, but the a is still open. Where does the second a go?" Let them run `cut-early-trap`.
- **Losing track of the furthest reach.** Ask: "If the current letter reaches only position 3, but an earlier letter reaches 5, where can the piece end?" Let them run `middle-piece`.

## Prerequisites

- Walking a string with an index, and tracking a running maximum.
- A table of last positions, one slot per letter.
- Merging overlapping ranges, as in intervals.

## Pattern

Greedy reach: one pass that keeps the furthest place the current piece must stretch to, with each letter's last position looked up from a table.

## Key insight

A piece can end at a position exactly when no letter up to there has a copy further right. So keep the furthest last position of any letter passed, and cut when the walk stands on it. Every place skipped would have split a letter, so cutting at each allowed place gives the most pieces.

## Questions that lead there

1. Show `question`. The first letter is an a. What must the first piece hold?
2. Stretching the piece takes in new letters. What do you have to check for each of them?
3. How would you do that with no cleverness? Show `grow`, then step through it. When is a piece finished?
4. Look at the blue rows in `grow`. What is being read again and again, and what could you work out once?
5. Show `spans` up to the tinted stretches. Where may a cut go? Then show the pieces.
6. As you walk, what one number tells you whether the piece can end here?
7. Show `sweep`, then step through it. At position 1 the b never comes back. Why is there no cut?
8. At position 4, what does the d do to `reach`?
9. Look at the crossed boxes at the end. Could any answer have cut there? So why is this the most pieces?

## Traps

- **Looking only at the first letter of a piece.** Ask: "What else has to fit inside this piece?" Let them run `first-letter-trap`.
- **Cutting at a letter that never comes back.** Ask: "The b ends here, but where does the second a go?" Let them run `cut-early-trap`.
- **Letting the reach move back.** A letter may end before the furthest one does. Ask: "The n is last at 1, but the m comes back at 5. Where can the piece end?" Let them run `middle-piece`.
- **Not starting a new piece after a cut.** The next length must count from the letter after the cut. Let them run `pairs-in-a-row`.

## Prerequisites

- Walking a string with an index, and tracking a running maximum.
- A table that maps each letter to a position.
- Saying why a greedy step is safe, at least informally.

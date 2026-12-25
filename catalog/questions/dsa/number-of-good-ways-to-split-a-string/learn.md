## Pattern

Two running counts, one built from each end, compared at every cut.

## Key insight

A set can follow a piece that only gains letters. The left piece gains one each time the cut moves right. The right piece loses one, so its counts are worked out first, by a walk from the end where it only gains letters too.

## Questions that lead there

1. Show `question`. How many different letters are in each piece? Is this cut fair?
2. How would you count the fair cuts with no cleverness at all? Show `recount`, then step through it.
3. How many letters does that read for a string of 100,000 letters?
4. When the cut moves one step right, what can happen to the left count?
5. What can happen to the right count? Can a set tell you which of the two happened?
6. In which direction could you walk so that the right piece only gains letters? Show `tails`, then step through it.
7. When does the count in `tails` go up, and when does it stay the same?
8. After position i joins the left piece, where does the right piece start? Which count do you read?
9. So how much work is left at each cut? Show `compare`, then step through it.
10. Could you drop the row of counts and keep only the number of copies of each letter? What would you do when a letter crosses the cut?

## Traps

- **Working out the right count from the total.** A letter in both pieces counts once in each. Let them run `trap-aabb`.
- **Skipping the cut next to the last letter.** It leaves one letter on the right, and that is a valid piece. Let them run `trap-ab`.
- **Reading the right count from position i instead of i + 1.** The letter at i has already joined the left piece. Let them run `example-1`.
- **Dropping a letter from the right side when its first copy crosses.** Another copy may still be there. Let them run `example-1`.
- **Counting letters instead of different letters.** Let them run `example-2`.

## Prerequisites

- Counting different items with a set.
- Working out a result for every position in one pass, and reading it in a later pass.

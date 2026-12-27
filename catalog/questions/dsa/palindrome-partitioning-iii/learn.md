## Pattern

Cut a string into exactly k parts at the lowest total cost: first the cost of every part, then the best place for the last part to start.

## Key insight

Once the start of the last piece is chosen, the letters before it are the same question on a shorter prefix, with one piece fewer. That answer never depends on the last piece, so it can be saved and reused.

## Questions that lead there

1. Show `question`. If I tell you where to cut, how do you count the letters to change?
2. Show `mirror-pairs`, one stage at a time. Which letters must be equal? Can one change ever fix two pairs?
3. How would you find the best cut with no cleverness at all? Show `cut-tree`, then step through it.
4. Which box in that tree was worked out twice? What two numbers describe a box?
5. With 100 letters and 50 pieces, how many different boxes can there be?
6. If you know the cost of a piece's inside, what more do you need for the whole piece? Show `piece-costs`, then step through it.
7. Which pieces must be filled first, and why?
8. Look only at the last piece of a cut. Once you know where it starts, what is left to decide?
9. Show `last-piece`, then step through it. Which box of the finished row goes with this start?
10. Cut in two, this string needs 0 changes. Why can't we return 0 for three?

## Traps

- **Charging one change for any piece that is not a palindrome.** Ask how many mirror pairs differ. Let them run `four-distinct-one-piece`: the answer is 2, not 1.
- **Counting each pair from both ends.** Comparing every letter with its mirror sees each pair twice. Let them run `example-3`, which gives 6 instead of 3.
- **Allowing fewer than k pieces.** An empty piece, or the best over all rows, does this. Let them run `example-4`: it gives 0, and the answer is 1.
- **Always cutting off the cheapest first piece.** One letter is always free, but the rest may then be costly. Let them run `example-2`, which gives 2 instead of 0.
- **Filling the costs row by row from the top.** The inside of a piece is in the next row down, so it isn't ready. Let them run `four-distinct-one-piece` again.

## Prerequisites

- What a palindrome is, and checking one from both ends inward.
- Reading and filling a grid with two indices.
- Recursion that solves the rest of a string.

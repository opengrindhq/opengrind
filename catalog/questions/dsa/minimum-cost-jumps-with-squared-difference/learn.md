## Pattern

Work out the cheapest cost of every index, one jump at a time, and turn each earlier index into a straight line so the best one can be read off quickly.

## Key insight

Multiply out the squared gap. One part depends only on where you land, so it can't change the winner. What is left from each earlier index is a straight line in the height you land at, and the best offer is the lowest line there.

## Questions that lead there

1. Show `question`. What does the single jump from the first index to the last cost? Can you beat it with one stop?
2. Suppose you know the cheapest cost of every index with one jump. How do you get the costs with two?
3. Show `offers`, then step through it. What does each earlier index offer, and which offer is kept?
4. Why does the new row start as a copy of the old one? Show `forgets` and step through it.
5. How many offers is that for 3,000 indices and 30 jumps?
6. Fix one earlier index. Its offer depends on the height x you land at. Multiply out the square. Which part is the same from every index?
7. What shape is the rest? Show `lines` as far as the other lines.
8. For a given height, which index makes the best offer? Now show the lowest line at each height.
9. Two lines meet, and one is lower at the middle height. Where can the other still win? Why only on one side?
10. Show `duel`, then step through it. For each step ask which line stays, and where the other goes.
11. Which boxes must you ask to find the lowest line at one height? Show `ask`, then step through it.
12. Why does an index ask before it adds its own line?

## Traps

- **Starting each row empty.** Then only routes with exactly k jumps count. Let them run `fewer-jumps-cheaper`.
- **Updating one row in place.** An index reached in this jump can then be left in the same jump. Let them run `example-1`.
- **Keeping the tree from the last jump.** It holds lines of later indices, so a route can step backward. Let them run `no-stepping-back`.
- **Throwing away the line that loses in the middle.** It may still be the lowest at one end. Let them run `example-2`.
- **Reading only the top box.** The lowest line may sit in a smaller box. Let them run `example-4`.
- **Charging the first index.** You start there without landing. Let them run `two-indices-one-jump`.

## Prerequisites

- Filling a row of best costs from the row before.
- Multiplying out a square, and the slope of a straight line.
- Halving a range, as in binary search.

## Pattern

A greedy choice found in one pass: work out what one move saves, then make the move where it saves the most.

## Key insight

Cutting a gap near its middle saves half its square, rounded down. A wider gap has a bigger square, so cut the widest one.

## Questions that lead there

1. Show `question`. Add up its bottom row. What does this list cost?
2. Put a new number between 1 and 4. Which differences change, and which stay?
3. What happens to the cost if the new number goes at the very end?
4. How would you find the best insertion with no cleverness at all? Show `every-cut`, then step through it.
5. Where in each row are the cheapest cells? Which rows save the most?
6. Think of a gap's cost as the area of a square. Show `gap-square` up to the uncut square. What do you still pay after a cut?
7. Show the cut near the end, then the cut near the middle. What makes the strips bigger?
8. So how much does the best cut of a gap of 7 save? And of any gap?
9. If you may cut only one gap, which one, and why is that safe? Let them say, then show the last step of `gap-square`, with the narrower gap.
10. What do you need to remember in one walk over the list? Show `widest-gap`, then step through it.

## Traps

- **Two equal halves of an odd gap.** Ask: "If the gap is 3, which two whole numbers do you get?" Let them run `odd-gap-trap`.
- **Comparing differences with their signs.** Ask what the widest gap is when the list only goes down. Let them run `reverse-pair`.
- **A 32-bit total.** Ask how big one square can be, and how many there are. Let them run `zigzag-row`.
- **Inserting at an end.** Ask what a new last number adds to the cost, and what it takes away.

## Prerequisites

- Arrays and a single pass over them.
- Integer division that rounds down.
- Saying why a greedy choice is safe, at least informally.

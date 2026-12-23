## Pattern

Add up a quantity over all pieces of a list by counting how many pieces each value decides. A monotonic stack finds how far each value reaches.

## Key insight

The total is the sum of every piece's largest value minus the sum of every piece's smallest. A value is the largest of `left × right` pieces: the starts it allows times the ends it allows, up to a bigger value on each side. When equal values share a piece, only the leftmost one counts it.

## Questions that lead there

1. Show `question`. What is the gap of the piece in the bracket? What is the gap of a piece of one value?
2. How many pieces does a list of 4 values have? And of 1,000?
3. You know the gap of a piece. What do you need for the piece one value longer? Show `every-piece`, then step through it.
4. A gap is a largest value minus a smallest one. Can you add up all the largest values apart from the smallest ones?
5. Take the 5 in the first example. Which pieces is it the largest of? Where can they start, and where can they end?
6. How many pieces is that, without listing them? Show `owners`, then step through its first four steps.
7. How could the same code find the sum of the smallest values? Step through the rest of `owners`.
8. For each value, how do you find what stops it on the left? Which earlier values can never stop anyone again? Show `reach-left`, then step through it.
9. What changes for the right side? Show `reach-right`.
10. What if the value that you meet is equal? Show `tied-claims`, then ask which copy should count the shared piece.

## Traps

- **Keeping the first value as the smallest.** Ask what happens to the smallest value when a lower one joins the piece. Let them run `trap-min-fixed`.
- **Letting equal values both claim a piece.** Ask who counts the whole list in `[1, 2, 1]` when we add up the smallest values. Let them run `trap-ties`.
- **Stopping at equal values on both sides.** Then nobody counts the shared piece. Let them run `trap-ties` that way too: the total is wrong again.
- **A 32-bit total.** The sum can pass a hundred trillion. Let them run `large-random-wide`.

## Prerequisites

- Nested loops over the start and end of a piece.
- A stack, with its push and pop.
- Keeping a running largest and smallest value.

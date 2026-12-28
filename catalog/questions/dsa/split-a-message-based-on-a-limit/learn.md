## Pattern

Guess the unknown total, check the guess with arithmetic, and build the answer only once.

## Key insight

Once the number of pieces is fixed, every tag is known, and so is the room in every piece. Adding up that room says whether the message fits, without cutting it.

## Questions that lead there

1. Show `question`. How many characters does the tag on piece 2 take, and how many are left for the message?
2. What would you have to know before you could cut the first piece?
3. Suppose someone told you there are 5 pieces. What do you know now about every piece?
4. How would you find the total with no cleverness at all? What does each wrong guess cost?
5. Do you have to cut the message to know that 4 pieces are too few? Show `search`, then step through it.
6. The count is settled. How does each piece know where to start and stop? Show `cut`, then step through it.
7. Does one more piece always hold more characters? Ask for a guess about 9 pieces and 10. Show `longer-tags`, then step through it.
8. What does that drop say about stopping early, or about a binary search on the count?
9. How do you add up the room in the full pieces without a loop over them? What changes in the sum when the count grows by one?

## Traps

- **One tag width for every piece.** Ask: "With 10 pieces, how wide is the tag on piece 2, and on piece 10?" Let them run `ten-pieces`: the early pieces come out one character short.
- **Stopping when the room shrinks.** Ask what 10 pieces hold when 9 pieces hold 36. Let them run `fourteen-pieces`: giving up at the first drop returns an empty list.
- **Forgetting the last piece's tag.** The last piece has less room than the limit. Let them run `five-pieces`: without that tag in the sum, 4 pieces look like enough, and the last one is too long.
- **Dividing the length by the room without checking the room.** Ask what a limit of 5 leaves beside the shortest tag. Let them run `tags-fill-the-limit`: the room is zero, so the division fails.

## Prerequisites

- Slicing a string by start and length.
- Counting the digits of a number.
- Keeping a running total through a loop.

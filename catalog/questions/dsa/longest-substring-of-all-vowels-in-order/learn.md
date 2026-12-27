## Pattern

A single pass that splits a string into pieces wherever a rule breaks, then checks each whole piece once.

## Key insight

A beautiful substring can't contain a drop, so it lies inside one piece between drops. If any part of a piece holds all five vowels, the whole piece does too, and it is at least as long. So only whole pieces need checking.

## Questions that lead there

1. Show `question`. Which two things must a beautiful substring have?
2. How would you find the longest one with no cleverness at all? Show `every-start`, then step through it.
3. In that picture, what does a letter out of order look like?
4. Look at the walk lengths after the first start. Why does each one get shorter by one?
5. How many reads is that for 500,000 letters that never step down?
6. Two walks stop at the same drop. Can the later one ever be the better one? Why not?
7. So how many walks do you need for each piece between drops? Show `one-pass`, then step through it.
8. At position 5 the first piece has five letters. Why is it not beautiful?
9. What ends the last piece?
10. What if we only checked for the five vowels? Show `out-of-order`, then step through it.

## Traps

- **Ignoring the order.** Ask: "Does this stretch ever step down?" Let them run `order-trap`.
- **Forgetting the last piece.** Ask what comes after the final letter, and who checks that piece. Let them run `exact-five`.
- **Checking the length against five.** Ask whether five letters are always five different vowels. Let them run `no-a`.
- **Ending a piece on a repeated letter.** Ask whether two equal letters in a row are out of order. Let them run `example-4`.
- **Starting the next piece one letter too early.** Ask which piece the letter just before the drop belongs to. Let them run `example-4`.

## Prerequisites

- Looping over a string with an index.
- Counting different letters with a set.
- Comparing letters by alphabetical order.

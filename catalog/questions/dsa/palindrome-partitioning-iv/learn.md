## Pattern

Grow every palindrome from its center, and keep a yes or no for every piece that touches an end of the string.

## Key insight

The outer pieces are named by one place each, so their answers fit in two rows. Only the middle piece has two free ends, and growing it from its center settles each size with one comparison.

## Questions that lead there

1. Show `question`. How many cuts do we make, and what must be true of each piece?
2. If someone hands you the middle piece, what do you know about the other two? Show `every-cut` at its start.
3. How would you find a cut with no cleverness at all? Step through `every-cut`.
4. Which piece gets read again and again along one row of the grid?
5. How many different first pieces does a string of n letters have? How many last pieces?
6. So what could we work out once and keep? Show `outer-pieces`, then step through it.
7. The middle piece can start and end anywhere. If you know that a piece is a palindrome, how much work is it to check the piece one letter wider on each side?
8. Where should the growing start, for an odd length and for an even one? Show `grow-middle`, then step through it.
9. When a pair differs, why is every wider piece round that center ruled out as well?
10. In the last step the letter alone fails. Why do we keep growing and not give up on that center?

## Traps

- **Taking the shortest first piece and sticking to it.** Ask: "What if the first piece had to be longer?" Let them run `shortest-first-trap`.
- **Forgetting to check the middle piece.** Ask what they know about the letters left between the two outer pieces. Let them run `abcab`.
- **Growing only from letters.** Ask for a cut whose middle piece has two letters. Let them run `example-3`.
- **Looking up the sides only at the widest size.** Ask which middle piece works when all the letters are the same. Let them run `three-same`.
- **Letting an outer piece be empty.** Ask what stands before a middle piece that starts at the front. Let them run `racecar-then-tail`.

## Prerequisites

- Checking whether a string is a palindrome by comparing letters from its two ends.
- Storing answers in a list to look them up later.
- Counting nested loops to estimate the running time.

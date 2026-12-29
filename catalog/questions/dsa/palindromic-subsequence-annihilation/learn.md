## Pattern

Dynamic programming over subsets: work out the best score for every set of letters still here, each leftover before the sets that need it.

## Key insight

The best score still to come depends only on which letters are left, not on how they were removed. Order doesn't change the total, so the piece that holds the first letter can go first, and only those pieces need a try.

## Questions that lead there

1. Show `question`. Which letters would you take out first, and what do they score?
2. Is it always right to take the longest piece? Show `longest-first`, then step through it. What did the long piece take that another piece needed?
3. How would you be sure to find the best score? How many orders is that when all twelve letters are the same?
4. In `abca`, take `b` and then `c`, or `c` and then `b`. What is left each time? Can the rest of the game tell which one you did?
5. So what do you need to know about the letters that are left? Which sets should you work out first?
6. Take one set of letters and look at its first letter. Does some piece have to take it? Does it matter if that piece goes first?
7. Show `every-set`. Why are only some of the boxes open? Then step through it, and before each step ask what the leftover letters are worth.
8. Why is every blue box already filled in when we need it?
9. How would you store a set of letters so that you can look its score up quickly?
10. Each letter is gone, in the piece, or left over. What does that say about the number of tries?

## Traps

- **Always taking the longest piece.** Ask what the leftover letters can still make. Let them run `longest-first-trap`: the rule gives 30, and the answer is 32.
- **One piece for each letter.** Ask whether a piece may mix letters. Let them run `letter-groups-trap`: grouping gives 9, and the answer is 25.
- **Cutting the string into runs of neighbouring letters.** Ask whether a piece may skip letters. Let them run `example-1`: cutting gives 4, because aba skips over the c. The answer is 10.
- **Stopping before the first letter alone is tried.** The loop over the other letters must also try none of them. Let them run `example-2`, where every piece is one letter: it gives 0, and the answer is 4.
- **Working from the largest set down.** The leftovers are looked up before they are worked out. Let them run `example-4`: it gives 4, and the answer is 5.

## Prerequisites

- What makes a string a palindrome, and what a subsequence is.
- Dynamic programming with a table that is filled from small cases to large ones.
- The bit operations and, or, exclusive or, and shift.

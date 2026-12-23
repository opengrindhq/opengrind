## Pattern

The k largest from many sorted rows: keep the best sum left in each row in a max-heap, and take the largest k times.

## Key insight

Fix one number of `a` and pair it with every number of a sorted `b`. That row of sums never rises as its partner gets smaller. So the best sum left overall is always the best one left in some row, and one waiting sum for each row is enough.

## Questions that lead there

1. Show `question`. What is the largest sum you can make, and which number of each array does it use?
2. How would you get the k largest with no cleverness at all? How many sums is that for 100,000 numbers in each array?
3. Would it be enough to add largest to largest, second to second, and so on? Show `by-rank`, then step through it.
4. Which number was in both of the best sums? What does that tell you about using a number once?
5. Put every sum in a grid, with sorted `a` down the side and sorted `b` across the top. Show the start of `rows`. What happens to the sums as you go left along a row?
6. So before taking anything, which cell of each row could be the largest of all?
7. Step through `rows`. After you take a sum, which one new cell do you have to work out?
8. Could a blank cell be larger than the sum you just took? Why not?
9. What gives you the largest waiting sum quickly, when one is added after each take?
10. When does a row have nothing more to add? Show `row-ends`, then step through it.

## Traps

- **Pairing by rank.** Adding only numbers in the same sorted position. Ask: "Can the largest number be in two of the best sums?" Let them run `top-pairs-trap`.
- **Dropping repeated sums.** Skipping a sum because an equal one was taken. Ask: "When two pairs give the same sum, how many places do they fill?" Let them run `repeated-top`.
- **Starting at the wrong end.** With both arrays sorted smallest first, the largest sum is in the last cell, not the first. Ask which pair makes the largest sum. Let them run `negatives`.
- **Walking off a row.** After the first cell of a row there is nothing to add. Have them trace `single-pair` by hand and say which index of the second array their code reads after taking the only sum.

## Prerequisites

- Sorting an array, and saying what its order tells you.
- A heap, or priority queue: a structure that hands back its largest item quickly.

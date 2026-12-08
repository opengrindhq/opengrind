## Pattern

Top-k search over sums of pairs, where each sum can only step down one partner at a time.

## Key insight

Sort both arrays. Each element of `a` gives a row of sums that falls as its partner moves down `b`. The best sum not yet taken is always the top of some row. So keep one candidate per row, take the largest, and then push that row's next partner down.

## Questions that lead there

1. What is the single largest sum you can make, and which element of each array does it use?
2. Once you have taken that sum, which combinations could come next? List the ones one step away from it.
3. If you sort `b`, what happens to a row's sums when its partner moves from the largest to the next one?
4. Within one row, can a sum further down ever beat one higher up?
5. So for each element of `a`, how many combinations do you need to track right now?
6. How would you find the largest of those tracked sums quickly, and what do you do after taking it?

## Traps

- **Pairing by rank.** The candidate sorts both arrays and adds the elements in the same position. Ask: does the largest number in the first array always belong with the largest in the second? Run `top-pairs-trap`.
- **Dropping repeated sums.** The candidate skips equal sums, or pushes the same pair twice. Ask: when two positions give the same sum, how many answers does that sum fill? Run `repeated-top`.
- **Sorting the wrong way round.** The candidate sorts both arrays smallest first and walks rows from the front, so the first sums out are the smallest. Ask: which pair gives the largest sum of all, and where does it sit after your sort? Run `negatives`.

## Prerequisites

- Sorting an array and reasoning about its order.
- Sums of pairs of positions, counting each pair once.
- A priority queue, or any structure that returns the largest of several candidates quickly.

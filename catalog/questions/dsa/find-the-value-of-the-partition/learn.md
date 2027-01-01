## Pattern

Sort the values, then compare neighbours only. The closest two values always end up side by side.

## Key insight

A split is worth the gap between two values, one from each side. So no split beats the smallest gap in the array. Nothing lies strictly between the closest two values, so a split can put one on each side and reach that gap. After sorting, those two are neighbours, which leaves `n - 1` gaps to measure.

## Questions that lead there

1. Show `question`. Which two values decide what this split is worth? Do the others matter?
2. Could a split ever be worth less than the smallest gap between two values of the array?
3. Show `closest-pair-split` up to the closest two. Is there a split with 10 as the largest of `nums1` and 13 as the smallest of `nums2`?
4. Now show the split. Where did every other value go, and why does it do no harm there?
5. So what is the question really asking for? How would you find it with no cleverness at all? Show `every-pair`, then step through it.
6. How many pairs is that for 100,000 values?
7. Could 1 and 13 be the closest two when 6 is in the array?
8. So which pairs are worth measuring, and how do you get them side by side?
9. Show `neighbour-gaps`, then step through it. What are the two parts at each cut, and why can the rest of the row be crossed out?
10. What happens when a value appears twice?

## Traps

- **Comparing neighbours in the order given.** Ask whether values next to each other in the input are close in size. Let them run `edge-unsorted-trap`.
- **Cutting the array where it stands.** The parts don't have to be a front and a back of the input. Let them run `example-4`.
- **Cutting the sorted values in the middle.** Ask whether the two parts must be the same size. Let them run `edge-typical`.
- **Starting the best gap at 0.** No gap is smaller than 0, so the answer never changes. Let them run `example-1`.
- **Sorting numbers as text.** In JavaScript, a sort with no comparator puts 10 before 6. Let them run `example-4`.

## Prerequisites

- Sorting a list of numbers.
- Walking a list once and comparing each value with the one before it.

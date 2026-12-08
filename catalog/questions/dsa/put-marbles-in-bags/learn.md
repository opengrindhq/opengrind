## Pattern

Split the problem into a fixed part and a part that depends on a choice of cuts, then rank the cut costs and pick the extremes.

## Key insight

The score of any split is the two end weights plus one cost for each cut. The end weights cancel out of the gap, so the question becomes choosing k - 1 cut costs for the highest and lowest totals. Ranking the costs answers both at once.

## Questions that lead there

1. If you fix the cuts, how do you compute the score? Can it be written as a sum over the cuts?
2. What is the cost of one cut, in terms of the two marbles beside it?
3. Which weights appear in every split's score, and does that help with the gap?
4. How many cuts does a split into k pieces use?
5. If you could pick any k - 1 costs, which ones would give the highest total? The lowest?

## Traps

- **Taking one cut too many.** Ask how many cuts k pieces need. Let them run `trap-extra-cut`.
- **Using the gap between marbles.** Ask which weights a cut adds to the score. Let them run `trap-differences`.

## Prerequisites

- Sorting a list of numbers.
- Splitting a sequence into contiguous pieces.
- Recognising a quantity that cancels out of a difference.

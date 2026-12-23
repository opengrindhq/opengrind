## Pattern

Greedy after rewriting the score: turn it into a fixed part plus one independent cost per cut, then sort the costs and take both ends.

## Key insight

A cut between two marbles adds the sum of their weights, wherever the other cuts go. The first and last weights are in every score, so they cancel. The gap is the k - 1 largest cut costs minus the k - 1 smallest.

## Questions that lead there

1. Show `question`. What does the middle piece cost, and why is its weight counted twice?
2. How many cuts make k pieces, and how many places are there to cut?
3. How would you find the gap with no cleverness at all? Show `every-split`, then step through it.
4. How fast does the number of splits grow?
5. Look at the green weights again. Which two are green in every split?
6. Suppose you make one more cut. Which weights does it add to the score? Show `price-of-a-cut`, then step through it.
7. Does that amount depend on where the other cuts are?
8. So which cuts does the highest split use, and which does the lowest? Show `two-extremes`, then step through it.
9. What happens to the first and last weights when you subtract the two scores?
10. Could the same cut be in both splits? Is that a problem?

## Traps

- **Taking one cut too many.** Ask how many cuts k pieces need. Let them run `trap-extra-cut`.
- **Pricing a cut by the difference of its marbles.** Ask which weights a cut adds to the score. Let them run `trap-differences`.
- **Forgetting the single piece.** Ask what is left to choose when k is 1. Let them run `one-piece-many`.
- **Sums that overflow.** Ask how large one cut cost can be, and how many are added. Let them run `zigzag-max`.

## Prerequisites

- Sorting a list of numbers and adding up its largest or smallest values.
- Splitting a list into runs of neighbours.

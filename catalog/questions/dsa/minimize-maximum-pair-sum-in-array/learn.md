## Pattern

Greedy pairing with two pointers: sort the numbers, then pair the two ends and move inward.

## Key insight

The largest number should take the smallest partner. In any split where it doesn't, trading its partner for the smallest number never raises the cost.

## Questions that lead there

1. Show `question`. If you pair 8 with 9, what is the cost of the split, whatever the other pairs are?
2. How would you find the best split with no cleverness at all? Six numbers have 15 splits. What about 100,000?
3. Which number is the hardest to place? Which partner adds the least to it?
4. Suppose a split puts 9 with 5, and 8 with 1. Show `swap`, only the first grid. Which of the two scores is worse?
5. Now let 5 and 1 trade places. Show the second grid. Why are both new scores lower than 9 + 5?
6. Would that trade ever raise the cost, whatever the numbers are?
7. With the largest and the smallest set aside, what is the problem for the numbers left?
8. What could you do once, at the start, so those two are always easy to find?
9. Show `ends`, then step through it. Which pair sets the cost, and is it the first one?
10. What if each number took its neighbour instead? Show `neighbours`, then step through it. Who is left for the largest number?

## Traps

- **Pairing neighbours in sorted order.** Ask: "Who does the largest number end up with?" Let them run `four-ascending`.
- **Pairing the ends in the order given.** Ask: "Is the first number in the input always the smallest?" Let them run `unsorted-input`.
- **Returning the first pair's score.** Ask: "Can a pair further in score more than the first one?" Let them run `inner-pair-largest`.

## Prerequisites

- Sorting a list of numbers.
- Walking a list from both ends at once.
- Saying why a greedy choice is safe, at least informally.

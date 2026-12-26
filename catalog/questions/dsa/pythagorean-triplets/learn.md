## Pattern

Sort the squares, fix the largest as the target, then close in on a pair with two pointers, `i` and `j`.

## Key insight

The largest value of a triple is always its longest side, so fix its square as the target. Then add the smallest and the biggest square below it. If the total is too small, the smallest has already had its biggest partner, so it can go. If the total is too big, the biggest has already had its smallest partner, so it can go.

## Questions that lead there

1. Show `question`. Which of the three picks has to be the longest side, and why? If they add the values themselves, show `values-not-squares` and step through it.
2. How would you find a triple with no cleverness at all? Show `every-triple`, then step through it.
3. What does one test tell you about the other triples? How many triples do 1,000 values have?
4. Fix the largest square as the target. What are you looking for among the smaller ones?
5. Put the squares in order, and add the smallest and the biggest below the target. If the total is too small, can that smallest square work with any other partner? Show `one-target`, then step through it.
6. And if the total is too big, which square can go? Show `too-big`, then step through it.
7. What do you do when a target has no pair? When can you be sure the answer is false? Show `next-target`, then step through it.
8. How many totals does one target take at most, and how many targets are there?

## Traps

- **Adding the values, not their squares.** Ask what 2, 3 and 5 give each way. Let them run `sum-trap`.
- **Trusting the list order.** Ask which value is the longest side when the list is 13, 5, 12. Let them run `order-trap`.
- **Trying only the largest square as the target.** Ask what happens when the largest value is in no triple. Let them run `planted-row`.
- **Moving the wrong one of i and j.** Ask whether moving j left can make a total bigger. Let them run `example-1`.
- **Stopping the targets too early.** Ask how many squares must sit below a target. With only three values the target is at position 2. Let them run `min-size-yes`.

## Prerequisites

- Sorting a list, and reading a sorted list from both ends.
- Comparing squares, so no square root is needed.

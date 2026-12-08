## Pattern

Choose the best k items by a score, then put the chosen items back in their original order.

## Key insight

The order of the answer does not change its total. So the choice is only about which values are biggest. Once those are chosen, their positions decide the order of the answer.

## Questions that lead there

1. If order did not matter, which k numbers would you take?
2. Does the answer have to keep the order of the list? What would change if it did not?
3. Can you find the k biggest values without trying every set?
4. Once you know the positions, how do you get the answer in the right order?
5. If a value shows up twice, how many times can it count?

## Traps

- **Sorting the answer by value.** Ask: "Does the answer have to keep the order of the list?" Let them run `keep-original-order`.
- **Counting a repeated value once.** Ask: "If 2 appears twice, do both copies count toward the total?" Let them run `repeats-count`.
- **Forgetting that every number can be negative.** Ask: "If all the numbers are negative, which ones should you keep?" Let them run `negatives-only`.

## Prerequisites

- Sorting a list by a key.
- Sorting positions, not only values.
- Reading the sum of a list of numbers.

## Pattern

Sort the values, then pair from both ends toward the middle.

## Key insight

The largest value should be paired with the smallest value. Any other choice puts two large values together, and their sum is bigger than the one a sorted pairing would give.

## Questions that lead there

1. Which value is the hardest to place in a pair with a small sum?
2. What is the smallest partner the largest value can have?
3. What happens to the score when two large values share a pair?
4. Once the largest and smallest are paired, what is left, and is it the same problem?
5. Does the order you are given the values in change the answer?

## Traps

- **Pairing neighbours in sorted order.** Ask which value the largest one gets paired with. Let them run `four-ascending`.
- **Pairing in the order given.** Ask whether the input order should decide the pairs. Let them run `unsorted-input`.
- **Reading only the first pair.** Ask whether the smallest and largest always make the biggest score. Let them run `inner-pair-largest`.

## Prerequisites

- Sorting an array.
- Two pointers that move from both ends.
- Why swapping two pairs never makes the largest sum smaller.

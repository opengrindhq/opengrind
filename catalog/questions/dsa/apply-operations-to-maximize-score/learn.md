## Pattern

Count how many chances each element has, then spend the limited operations on the best chances first.

## Key insight

Each block has exactly one winner, and an element wins a rectangle of blocks bounded by the nearest elements that stop it. Those bounds come from one pass over the array with a stack for each side. With the counts in hand, the greedy choice is to take the largest values first.

## Questions that lead there

1. If you knew which element wins each block, how many blocks would each element win?
2. What stops an element from winning a block to its left? What stops it on its right?
3. When two elements tie, which one wins a block that contains both?
4. Given a count of blocks for each element, which element should you multiply by first?
5. Can you find the stopping points for every element in one pass each way, instead of scanning from each?

## Traps

- **Ties on the right.** Ask: "If two elements tie, which one should keep the block?" Let them run `equal-scores-tie`.
- **Index order.** Ask: "With one operation, which element is worth most?" Let them run `index-order-trap`.
- **Repeated factors.** Ask: "Does 8 have more different primes than 6?" Let them run `repeat-factors`.

## Prerequisites

- Monotonic stacks: keeping a stack in sorted order to find the nearest larger or smaller element.
- Modular exponentiation.
- Sieving primes, or counting distinct prime factors.

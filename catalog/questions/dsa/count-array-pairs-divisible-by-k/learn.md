## Pattern

Group by what matters: replace each number with its gcd with k, count the groups, then compare groups instead of numbers.

## Key insight

A number can only supply the part it shares with k. Two numbers make a product divisible by k exactly when their shared parts do.

## Questions that lead there

1. Show `question`. Can 2 and 6 work with k = 4, when 4 divides neither of them?
2. How would you count the pairs with no cleverness at all? Show `every-product`, then step through it.
3. How many pairs is that for 100,000 numbers?
4. Write 6 as 2 × 3. Which of those two helps to build a 4?
5. So which part of a number is worth keeping? How would you find it?
6. What do 6 and 10 have in common when k is 4? Show `shared-parts`, then step through it.
7. Every shared part divides k. What does that say about how many groups there can be?
8. Take one number from each of two groups. What tells you whether they work? Does it matter which ones you took?
9. How many pairs does one such check settle? Show `group-pairs`, then step through it.
10. What about two numbers from the same group?

## Traps

- **Needing one number to be divisible by k.** Ask whether each number could supply half of k. Let them run `trap-two-products`.
- **Counting c × c inside a group.** That pairs a number with itself and counts the others twice. Let them run `example-2`.
- **Forgetting pairs inside a group.** Let them run `same-values-work`, where there is only one group.
- **Multiplying the shared parts in 32 bits.** In C++ and Java the product overflows. Let them run `large-values-trio`.
- **Keeping the count in 32 bits.** Let them run `max-k-one`, where every pair works.

## Prerequisites

- Divisibility and factors.
- The greatest common divisor, and Euclid's way to find it.
- Counting with a hash map.

## Pattern

Combinatorics: sort what you count by a small number, here how many positions are unfixed. Count each size as a choice times an order, then add up the few sizes.

## Key insight

`k` is at least `n - 4`, so at most four positions are unfixed. For `m` unfixed positions there are `C(n, m)` ways to choose which ones. Their own numbers must then go back so that none is fixed. Call the number of ways the no-fixed orders: 1, 0, 1, 2 and 9 for `m` from 0 to 4, whatever `n` is. The answer is the sum of choices times no-fixed orders.

## Questions that lead there

1. Show `question`. Why does the third permutation not count? Why does the second one count when `k` is 3?
2. How would you count with no cleverness at all? How many permutations would that check for `n = 12`?
3. If at least `k` positions are fixed, how many can be unfixed? What is the most that can ever be?
4. Show `by-unfixed`. Can exactly one position be unfixed? Guess, then step on.
5. Two positions are unfixed. What must their numbers do? Step on: how many pairs are there?
6. Could one permutation be counted under two different sets of unfixed positions?
7. Show `no-fixed-orders`. With three positions, how many orders are there, and how many leave some position fixed? Step on to check.
8. Work out the green number for four positions before the last step shows it.
9. Show `table-sum` and step through it. Which entries does the sum really read? What happens when `n` is 10^15?
10. Write out `10! ÷ 7!`. What cancels?
11. Show `short-sum` and step through it. How many numbers are multiplied at most, and does that depend on `n`?
12. The product is reduced modulo 1000000007. Can you still divide it by 6? What do you do instead?

## Traps

- **Counting exactly k fixed points.** Ask: "Does the permutation with all six fixed count when k is 4?" Let them run `exact-only-trap`.
- **Returning 0 when k = n.** Ask: "How many permutations fix every position?" Let them run `four-four`.
- **Stopping at three unfixed positions.** Ask: "How many can be unfixed when k is n - 4?" Let them run `ten-six`.
- **Dividing the reduced product by m!.** Ask: "Does 6 still divide the product after you took the remainder?" Let them run `full-big`.

## Prerequisites

- `C(n, m)`, the number of ways to choose `m` things from `n`.
- Factorials, and the number of orders of a few things.
- What a remainder is, and dividing under a prime modulus with a modular inverse.

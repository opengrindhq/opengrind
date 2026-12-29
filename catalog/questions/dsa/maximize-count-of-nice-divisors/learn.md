## Pattern

Turn a counting question into a product, find the best size for each piece, then work out the product with fast power.

## Key insight

A nice divisor uses each prime at least once, so a prime with power 5 gives 5 choices. The count is the product of the powers. Splitting a 3 off any power of 5 or more makes that product bigger, so the best answer is 3s, ending in a 4 or a 2 when 3 doesn't divide the budget.

## Questions that lead there

1. Show `question`. Which divisors of 18 are nice, and why not 9?
2. Take 288, which is five 2s and two 3s. What does a divisor have to choose? Show `powers` with its first group.
3. Which rows and columns can't hold a nice divisor? Show the next group.
4. So how many are left, and what does the count depend on? Show the last group.
5. Does it matter which primes we use?
6. How would you find the best split of 7 factors with no cleverness at all? Show `budgets`, then step through it.
7. Why is each smaller budget worth storing?
8. From which budget on does one prime alone stop being best?
9. What does splitting a 3 off a power of 10 do to the product? Off a 5? Off a 4?
10. Show `hand-out`, then step through it. Why does it stop at 4?
11. How many passes would a billion factors take? What does every pass have in common?
12. How do you multiply many equal numbers quickly? Show `pair-up`, then step through it.

## Traps

- **Counting power + 1 choices.** Ask what it means to use a prime zero times. Let them run `example-1`.
- **Wasting one leftover factor.** Ask what 3 and 1 multiply to, and what 4 gives. Let them run `four-factors-trap`.
- **Giving every prime the power 2.** Ask what three 2s make against two 3s. Let them run `six-factors`.
- **Comparing remainders in the table.** Ask whether a larger count always has a larger remainder. Let them run `hundred-factors`.
- **Using the formula on a budget of 1.** Ask how many 3s there are to take back. Let them run `one-factor`.

## Prerequisites

- Prime factors and divisors.
- Loops, and a list that stores earlier answers.
- Remainders of a product.

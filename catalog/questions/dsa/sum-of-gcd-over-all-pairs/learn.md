## Pattern

Count pairs by the value of their gcd, then use a sieve and prefix sums so each value of n costs one pass.

## Key insight

A pair with gcd d is just d times a pair of numbers that share no factor. For a larger number b, the count of smaller partners that share no factor with it is fixed, so the same table answers every block.

## Questions that lead there

1. Write out every pair for n = 4 and its gcd. What do most of them equal?
2. How many pairs does brute force check when n is 5000?
3. If two numbers both divide by d, what is their gcd? Could it be bigger than d?
4. Once you divide a pair by its gcd, what do the two results have in common?
5. For a fixed b, how many smaller numbers have no factor in common with it?
6. Can you count those for every b once, and reuse them for each d?

## Traps

- **Stopping one number early.** Ask whether the largest number ever gets a partner. Let them run `two`.
- **Counting every pair of multiples.** Ask what the gcd of 2 and 4 really is, and how many times the method adds that pair. Let them run `six`.
- **Starting the sum at the number 1.** Ask whether the number 1 can be paired with itself, and what the first useful count index is. Let them run `one`.

## Prerequisites

- Euclid's method for the greatest common divisor.
- Prefix sums over an array.
- The idea of a sieve that fills a table for every number up to a limit.

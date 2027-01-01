## Pattern

Mo's algorithm: answer many range questions, all known in advance, by moving one window through them in an order that keeps the moves short.

## Key insight

When one position joins the window, it pairs with every value inside that has the same prime product. So a count of each product gives the new total in one step, and a good order of ranges keeps the number of steps small.

## Questions that lead there

1. Show `question`. Which pairs in the range 0 to 4 are twins, and why is 2 not a twin of 6?
2. What one number could stand for a value's set of primes, so that twins get the same number? Try it on 6 and 12.
3. What should that number be for 1?
4. For one range, how do you count the twin pairs in a single walk? Show `recount`, then step through the first range.
5. Step on through the other ranges. Which positions are read again?
6. How many reads could 30,000 ranges over 30,000 values need?
7. The counts for one range are ready. The next range is one position longer. What changes in the total?
8. What changes when a position leaves? Show `slide`, then step through it.
9. Must we answer the ranges in the order asked? Show `order` at its start: what makes that order slow?
10. Which order would keep both ends from jumping? Step through `order`.
11. Inside one block, how far can the left end move for each range? How far can the right end move in the whole block?

## Traps

- **Matching equal values only.** Ask: "Does 2 pair with 4?" Let them run `equal-values-trap`.
- **Dropping the last prime.** After the trial division, what is left above 1 is a prime too. Without it, 5 and 7 both get the product 1. Let them run `prime-powers`.
- **Pairing values that share only some primes.** 3 and 15 share the prime 3 but are not twins. Let them run `one-prime-twin`.
- **Subtracting before lowering the count.** The position that leaves would count itself as its own partner. Let them run `example-1`.
- **Returning answers in the order they were worked out.** Store each under its range's own number. Let them run `example-4`.

## Prerequisites

- Finding the primes of a number by trial division.
- Counting equal items with a hash map.
- A window with two ends that move one position at a time.
- Sorting by more than one rule.

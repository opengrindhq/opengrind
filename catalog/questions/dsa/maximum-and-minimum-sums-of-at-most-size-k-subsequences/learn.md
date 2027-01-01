## Pattern

Contribution counting: sort, then ask how often each value is the smallest and how often the largest.

## Key insight

With the two ends fixed, only the number of elements between them matters. At most `k - 2` of those can join, and running totals of the counts give each value's share in one step.

## Questions that lead there

1. Show `question`. Which elements of a subsequence decide what it adds?
2. How would you get the total with no cleverness? Show `every-start`, then step through it.
3. At the last step, what do the orange subsequences have in common? Did we need to build each one?
4. Does the order of the list change any smallest or largest? So what may we do to the list first?
5. Fix a smallest and a largest. Which elements can still join, and how many of them at most?
6. Show `free-middle`. One more element lies between the ends. What can each old way do with it?
7. Which old ways can't take it? How many are there?
8. Show `value-walk` at its start. Why does every row hold the same counts in the same order?
9. Step through it. Where do a value's row and column come from, without adding them up again?
10. What does a value add when it is alone?

## Traps

- **One element too many.** The two ends already use two of the `k` places. Ask how many are left for the middle. Let them run `size-k-plus-one-trap`.
- **Not sorting.** Ask what "between the ends" means in the list as given. Let them run `unsorted-five`.
- **Counting a single element once.** It is both the smallest and the largest. Let them run `k-is-one`.
- **Giving every pair a way when `k` is 1.** Ask how long a pair is. Let them run `example-2`.

## Prerequisites

- Sorting, and prefix sums.
- Binomial coefficients, as the number of ways to pick `r` things from `m`.
- Arithmetic modulo a prime, with an inverse in place of a division.

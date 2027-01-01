## Pattern

Build the answer instead of searching for it: fix one property of the sum, then pick only numbers that fit it.

## Key insight

If the sum is a multiple of 6, every multiple of 2 or 3 shares a factor with it. With 2 and 3 in the list, the overall gcd is 1.

## Questions that lead there

1. Show `question`. How would you check that this list is cool?
2. Can one number work? Can two? What does a factor of both `a` and `a + b` say about `b`?
3. How would you find a list for `n = 4` with no cleverness at all? Show `try-each`, then step through it.
4. In those sets, what does 5 need from the sum? What does 7 need? What happens with more primes?
5. Could we choose what the sum is divisible by before we choose the numbers? Which numbers would then always be safe?
6. Which two small numbers keep the overall gcd at 1, whatever else joins them? Show `build-list`, then step through it.
7. The list is long enough, but the sum is off. What is the smallest change that could fix it?
8. If we put 8 in, what remainder must the number we take out have? Show `fix-sum`, then step through it.
9. Does the plan work for `n = 3`? Which remainder would the third number need?

## Traps

- **Never fixing the sum.** Ask for the sum of 2, 3, 4, 6, 8, 9, and what 3 shares with it. Let them run `six`.
- **Swapping in the next multiple without checking.** For `n = 4` that gives 2, 3, 4, 8. Ask for the new sum. Let them run `four-numbers`.
- **Using the same plan for three numbers.** Ask what the third number must leave when divided by 6. Let them run `three`.
- **Filling with even numbers only.** Ask how many even numbers there are up to 60000. Let them run `max-size-row`.

## Prerequisites

- The greatest common divisor, and what it means to share a factor.
- Remainders, and how they add up.

## Pattern

Split a number into factors, one at a time, and recurse on what is left over.

## Key insight

If the factors are chosen in non-decreasing order, each combination appears once, and the last factor is the value left over. Checking factors only up to the square root of what is left finds every split.

## Questions that lead there

1. Which pairs of factors does 12 have? Which combinations of three or more factors does it have?
2. After you pick one factor, what is left to split? Is that the same kind of problem?
3. If you choose 2 and then 3, can you also choose 3 and then 2 and get something new?
4. Why can you stop looking for factors once they pass the square root of what is left?
5. What must the next factor be at least, so that no combination is listed twice?

## Traps

- **Stopping at pairs.** Ask: "Can 30 be split into three factors?" Let them run `three-primes`.
- **Listing the number itself.** Ask: "Is one factor a product of two or more factors?" Let them run `prime-97`.
- **Repeats in a different order.** Ask: "Is 2 then 32 different from 32 then 2 here?" Let them run `power-of-two-64`.

## Prerequisites

- Divisibility and prime factors.
- Recursion with a list of choices built up along the way.

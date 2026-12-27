## Pattern

Meet in the middle: list every subset sum of each half, sort both lists, then join them with two pointers.

## Key insight

Any subset's sum is one left sum plus one right sum, and each half has few sums. With both lists sorted, a right sum that is too big for one left sum is too big for every later one. So one pass finds the best partner for each left sum.

## Questions that lead there

1. Show `question`. Which numbers would you take here, and how close to the limit do they get?
2. What if you always take the largest number that still fits? Show `greedy`, then step through it.
3. How would you find the answer with no cleverness at all? Show `every-subset`, then step through it.
4. How many subsets do 40 numbers have? How many do 20 have?
5. Cut the array into a left half and a right half. How can you describe the sum of any subset now?
6. You have every sum of `[9]`. Now 7 joins. How do you get the new sums from the old ones? Show `half-sums`, then step through it.
7. Why is it safe to drop a sum as soon as it passes the limit?
8. Take one left sum. Which single right sum do you want with it?
9. A right sum is too big for this left sum. What about the next left sum, which is larger? Show `walk`, then step through it.
10. Why can you cross out the cells to the left of a total without adding them up?
11. How many sums do you store and sort for 40 numbers?

## Traps

- **Taking the largest number first.** Ask what the 5 leaves room for. Let them run `largest-first-trap`.
- **Leaving out the empty subset of a half.** Without a 0 in each list, the answer can't come from one half alone. Let them run `example-2`.
- **Treating a total equal to the limit as too big.** The limit itself is allowed. Let them run `example-1`.
- **Moving the wrong marker when a total is too big.** A larger left sum only makes it bigger. The right sum has to come down. Let them run `exact-hit`.
- **Forgetting to sort.** A right sum is dropped for good only because the left sums keep growing. Let them run `example-4`.
- **Returning the last total instead of the best one.** Totals can fall on the way. Let them run `increasing`.

## Prerequisites

- Listing the subsets of a small list.
- Sorting a list, and walking it from either end.
- What doubling does: 2^20 is about a million, and 2^40 is about a trillion.

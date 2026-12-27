## Pattern

Binary search on the answer. Guess a value, count the products at most that guess, and let the count rule out one side.

## Key insight

The k-th smallest is the first value with at least k products at or below it. A higher value never counts fewer, so one count settles a whole side. For each number of the first list, the numbers that fit are all at one end of the second: the left end for a positive, the right end for a negative.

## Questions that lead there

1. Show `question`. Which product is third smallest, and how did you find it?
2. What is the simplest way to get it for any k? Show `every-product`, then step through it. How many products do two lists of 50,000 numbers make?
3. Look at the row for 4 and the row for -5. Which way does each one run?
4. Now guess that the answer is -6. In the row for 4, which numbers of nums2 give -6 or less? Can you tell without multiplying?
5. Do the same for -5. Why does the sign turn round, and which way must 1.2 round? Show `one-count`, then step through it.
6. When does the row for 0 count?
7. Two products are -6 or less, and we want the third. What does that say about the answer?
8. What is the simplest way to use these counts? Show `each-value`, then step through it. Can the count ever fall?
9. If the count never falls, which values does one count rule out? Which guess would you try first? Show `halve-range`, then step through it.
10. Why is the value you return always a real product?

## Traps

- **Rounding down for a negative.** Ask which numbers of nums2 pair with -3 to give -10 or less. Let them run `negative-divisor-trap`: it returns -11, not -9.
- **Dropping the fraction for a positive.** Integer division in C++ and Java does this, and it rounds a negative result up. Let them run `single-pair`: it returns -8, not -6.
- **Counting the left end for every number.** Ask which way the row for a negative runs. Let them run `example-2`.
- **Skipping zeros.** Ask what a zero adds when the guess is 0 or more. Let them run `zeros-mixed`: it returns 3, not 0.
- **Starting lo at the product of the two first numbers.** Ask what two negatives make. Let them run `example-2`: it returns 15.
- **A middle that rounds toward zero.** Ask what mid is when lo is -5 and hi is -4. Let them run `single-pair`: the loop never ends.
- **Numbers of 32 bits.** Ask how large a product can get. Let them run `extreme-positives`.

## Prerequisites

- Binary search on a sorted list, for the first number at or above a limit.
- Dividing both sides of an inequality by a negative number.
- What a place in order means when values repeat.

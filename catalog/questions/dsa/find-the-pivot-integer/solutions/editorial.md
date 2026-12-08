## Add up both sides for every x

Try each x from 1 to n. For each one, add the numbers from 1 to x, add the numbers from x to n, and return the first x where the two sums match. If none match, return -1.

Each candidate costs about n steps to add up, and there are n candidates, so the time is O(n²). The space is O(1). At the limit of 1,000 that is around a million additions done in fast built-in loops, which is fine at the stated limits.

## Walk x with running totals

The sum from x to n is the grand total from 1 to n, minus the sum from 1 to x - 1. Keep the sum from 1 to x as x grows, and get the right side from the grand total with a small correction. The loop is O(n) in time and O(1) in space.

On `n = 49` the grand total is 1,225. At x = 34 the left side is 595 and the right side is 664. At x = 35 both are 630, so return 35. At x = 36 the left side is 666 and the right side is 595, so the sums have already passed each other and matched at 35.

## Compare with the grand total once

Set the two sums equal. The left side is x(x + 1)/2. The right side is n(n + 1)/2 minus (x - 1)x/2. Simplifying, both sides agree exactly when x² equals n(n + 1)/2. So the grand total must be a perfect square, and its root is the only possible pivot.

Compute the grand total, take its whole-number square root, and check that squaring the root gives the total back. That is O(1) time and O(1) space. Integer rounding is corrected with two small loops, so a root that comes out one short is never missed.

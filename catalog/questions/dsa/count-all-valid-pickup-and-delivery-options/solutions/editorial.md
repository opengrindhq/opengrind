## Add one order at a time

Start with one way for zero orders. Suppose the first `i - 1` orders have `W` valid sequences. Each of those sequences has `2(i - 1)` events. Add order `i`. Its pickup and delivery go into the `2i` positions of the longer sequence. The pickup must come before the delivery, so the pair is a choice of two positions out of `2i`, with the earlier one taken by the pickup. That is C(2i, 2) = i × (2i − 1) choices. Each of the `W` sequences gives that many, and none of them repeat, so the count multiplies:

W_i = W_(i−1) × i × (2i − 1), with W_0 = 1.

Taking the remainder after each multiplication keeps every value small. The product gives the same answer as the closed form (2n)! / 2^n, but the closed form needs numbers far too large to hold.

Here is the check for n = 4: W_1 = 1 × 1 × 1 = 1, W_2 = 1 × 2 × 3 = 6, W_3 = 6 × 3 × 5 = 90, and W_4 = 90 × 4 × 7 = 2520.

The loop runs n times and keeps two numbers, so the work is O(n) time and O(1) space.

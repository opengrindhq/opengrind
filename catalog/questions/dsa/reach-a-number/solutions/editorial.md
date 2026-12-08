## Try every pattern of directions

For each move count k, starting at 1, try all 2^k patterns of left and right moves and check whether one lands on the target. The method is correct because every route is checked, but the work doubles with each extra move. At k = 30 there are already over a billion patterns. Time is O(2^k) for the answer k, space O(k).

## Walk up the totals, stop at an even gap

Work with the absolute value of the target, since a route to -6 is the mirror image of a route to 6. Add 1, 2, 3 and so on to a running total.

Flipping a move of length L turns its +L into -L, which lowers the total by 2L. So after k moves, the total can be brought down to the target exactly when the total is at least the target and the gap between them is even. Stop at the first k where both hold.

The totals grow quickly, so even at a target of a billion the loop runs only about 45,000 times. Time is O(sqrt(target)), space O(1).

Walkthrough on the target 7 from example 3. The running totals are 1, 3, 6, 10 and 15. At 6 the total is too small. At 10 the total is big enough, but the gap is 3, which is odd, so no set of flips closes it. At 15 the gap is 8, which is even. Flip the move of length 4, since 15 - 2 × 4 = 7. The answer is 5 moves: 1 + 2 + 3 - 4 + 5 = 7.

## Check every pair

Try each pair of positions and stop at the first pair whose values add up to the target. This is correct and simple. It makes about n^2 / 2 checks, which is too slow for 30,000 values when the answer sits near the end. The sorted order is not used at all.

## Search for each partner

For each value, the partner needed is the target minus that value. Binary search the rest of the list for it. Sorted order makes each search take O(log n) time, so the whole run is O(n log n). It uses O(1) extra space. It is fast enough at this size, but each value still gets its own search.

## Walk in from both ends

Put one position on the first value and one on the last. Add the two values.

Take the list 1, 3, 4, 6, 10 with target 10. The sum of 1 and 10 is 11, which is too big, so the right position moves left to 6. The sum of 1 and 6 is 7, which is too small, so the left position moves right to 3. The sum of 3 and 6 is 9, still too small, so the left position moves to 4. The sum of 4 and 6 is 10. The answer is positions 3 and 4.

Why can a position be dropped? If the sum is too small, the left value is too small to pair with the current right value. It is also too small to pair with any value to the left of the right position, because those are no bigger. So it can never be part of the answer. The same argument holds on the right.

The time is O(n), since each step moves one position inward and there are at most n steps before the two meet. The extra space is O(1).

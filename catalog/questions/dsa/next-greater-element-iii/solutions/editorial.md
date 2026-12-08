## Try every rearrangement

Write the digits of `n` in every possible order, read each order as a number, keep the smallest one that is bigger than `n`, and return it if it fits in 32 bits. Otherwise return `-1`.

This is correct for every input. A number has at most ten digits, so at the limit there are about 3.6 million arrangements, and the approach is quick enough to check at that size. Its time is O(d!) for d digits, and the space to hold the arrangements is O(d!) too. The work grows factorially, so it would not scale to longer numbers.

## Find the pivot, swap, reverse the tail

Look for the rightmost place where a digit is smaller than the digit after it. Call that place the pivot. Everything to the right of the pivot is in decreasing order, so no rearrangement of that tail can go up.

Take the last digit in the tail that is still bigger than the pivot digit. Swap the two. The tail is still in decreasing order, so reversing it gives the smallest possible tail. Check the result against 2^31 - 1.

Walk through `1342`. Scanning from the right, `4` then `2` falls, so `4` is not a pivot. `3` then `4` rises, so the pivot is the `3`. In the tail `4 2`, the only digit bigger than `3` is `4`. Swap them to get `1 4 3 2`, then reverse the tail `3 2` to get `2 3`. The answer is `1423`.

Each step scans the digits at most a few times, so the time is O(d), and the space is O(d).

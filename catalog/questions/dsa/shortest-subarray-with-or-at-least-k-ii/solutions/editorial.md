## Try every start, then extend to the right

For each start position, extend the run to the right and OR the numbers together. The first end where the OR reaches `k` gives the shortest good run from that start, so stop there. Keep the shortest length over all starts, or `-1` if none reached `k`. This is correct, but with 200,000 numbers there are about 20 billion pairs of ends to try in the worst case: O(n²) time, O(1) space.

## Slide a window with a count for each bit

Grow a window on the right. Adding a number to the window never removes a bit from its OR, so the OR only grows as the window grows. Keep a count, for each of the 30 bits, of how many numbers in the window have that bit set. From those counts the window's OR is always known: a bit is set when its count is above zero.

While the window's OR reaches `k`, record its length, then drop the left number. Dropping a number can only clear bits, so the window's OR can only fall. The last length recorded for each right end is the shortest good run that ends there.

On the example `nums = [4, 2, 1, 1]` with `k = 5`, the window grows to `[4]` with OR 4, which is too small. Adding 2 gives `[4, 2]` with OR 6, which reaches 5, so record length 2. Dropping the 4 leaves `[2]` with OR 2, which stops the shrinking. Later windows `[2, 1]` and `[2, 1, 1]` both give OR 3, so the answer is 2.

Each number is added once and removed at most once, and each step checks 31 bit positions. The time is O(31n), which is linear, and the space is the 31 counters.

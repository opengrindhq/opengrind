## Scan the whole history

Keep every time that has been pinged. On each ping, add the new time, then count the stored times that fall in the range from t - 3000 to t. This is correct because it uses every request. Each ping reads the whole history, so the time is O(n) per ping and the space is O(n).

## Binary search the sorted history

Times arrive in increasing order, so the stored list stays sorted without any extra work. On each ping, search for the first stored time that is at least t - 3000. Every time from that point to the end is in range, so the count is the list length minus that position. The time is O(log n) per ping, and the space is O(n).

## Drop expired times from the front (optimal)

Keep only the times that are still in range, in a double-ended queue. On each ping, add the new time at the back. Then pop times from the front while they are older than t - 3000. The queue's size is the answer. A time that expires is older than every time still in the queue, so it always sits at the front. Each time is added once and removed at most once, so the time is O(1) amortized per ping. Times are whole numbers that strictly increase, so at most 3001 of them fit in the range. The space is O(1), bounded by that number.

## Walk through example 1

Pings at 5, 2000 and 3005. After 5 the queue holds [5], so the answer is 1. After 2000 it holds [5, 2000], so the answer is 2. For 3005 the range starts at 5, which is not expired, so nothing is popped. The queue holds [5, 2000, 3005], and the answer is 3.

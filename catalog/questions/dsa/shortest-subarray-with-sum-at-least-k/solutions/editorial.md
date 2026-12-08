## Check every subarray

Try every starting position. From each one, add the numbers to the right one at a time and record the length whenever the total reaches k. With negative numbers a longer run can be the one that reaches k, so every end has to be checked. That makes O(n²) time with n numbers, and O(1) extra space. At the largest size it does billions of additions, so it is far too slow.

## Running totals with a queue of candidate starts

Write the running totals as P[0] = 0, then P[i] = nums[0] + ... + nums[i-1]. The total of the numbers from start i up to end j is P[j] - P[i]. For each end j, we want the largest start i with P[j] - P[i] >= k, since the largest start gives the shortest run.

Keep a queue of starts whose totals rise from front to back. Two rules keep it useful:

- A start with a total that is not smaller than a later start's total can be dropped. The later start is closer to every future end and is no larger, so it always gives a run at least as short.
- At an end j, while the front start gives a total of at least k, record the run's length and drop that start. Its later ends are longer, so it is finished.

On the first example, nums = [1, 4, -2, 3] with k = 6, the running totals are 0, 1, 5, 3, 6. At the last total, 6, the front start is 0 and 6 - 0 = 6 reaches k, so the run has length 4. The starts with totals 1 and 3 stay in the queue, but 6 - 1 = 5 and 6 - 3 = 3 are both below 6, so the answer is 4.

Each start enters and leaves the queue once, so the time is O(n) and the extra space is O(n).

## Mark every meeting day in a set

Go through each meeting and add every day from its start to its end into a set. The number of distinct days in the set is the number of busy days, so the answer is `days` minus the size of the set. This is correct, and it is easy to write. But a meeting can run for up to a billion days, and there can be 100,000 meetings. The work follows the total length of the meetings, which can reach 10^14. Time and space are O(sum of meeting lengths).

## Sort by start, then count the covered stretches

The trick is to count covered days in blocks, not one by one. Sort the meetings by start day. Keep one block, the run of covered days so far, with a start and an end.

Take the next meeting. If its start is after the block's end, the block is finished: add its length to the total and start a new block. Otherwise the meeting starts on or before the block's last day, so extend the block's end to the larger of the two ends. Taking the larger end matters: a meeting that sits inside the block must not shorten it.

After the last meeting, add the final block. The answer is `days` minus that total.

Take `days = 10` and meetings `[2, 3], [3, 5], [9, 9]`. Sorted, they are already in order. The first block starts at `[2, 3]`. The meeting `[3, 5]` starts on day 3, which is inside the block, so the block grows to end at 5. The meeting `[9, 9]` starts after day 5, so the block 2 to 5 is closed: 4 days. The new block is 9 to 9, one day. Total covered: 4 + 1 = 5. The answer is 10 - 5 = 5.

Time is O(n log n) for the sort, and space is O(n) for the sorted copy.

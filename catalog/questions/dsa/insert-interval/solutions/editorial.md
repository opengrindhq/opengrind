## Add the interval, sort, and merge everything

Put the new interval into the list and sort everything by start. Now any overlap is between neighbours: walk the sorted list, and keep the last merged interval. If the next interval starts at or before its end, extend its end to the larger of the two. Otherwise start a new interval. Intervals that only touch at an end count as overlapping, so the test is "starts at or before the end". Sorting takes O(n log n) time, and the walk takes O(n). The output needs O(n) space.

## One pass in three parts

The list is already sorted, so one walk is enough. Split the walk into three parts.

First, copy each interval that ends before the new one starts. None of them can touch it.

Second, merge each interval that starts at or before the new one's end. Keep the smallest start and the largest end seen. These intervals form one run in the middle of the list, so the run is consumed in a single loop.

Third, copy the rest. They all start after the merged interval ends, so they need no change.

Take `intervals = [[1, 2], [4, 6], [8, 9]]` with the new interval `[2, 5]`. The first interval ends at 2, which is not before 2, so it is in the middle run. Merge `[1, 2]` with `[2, 5]`, which gives `[1, 5]` so far. Then `[4, 6]` starts at 4, which is at or before 5, so merge it: `[1, 6]`. Then `[8, 9]` starts after 6, so the middle run stops there. The answer is `[[1, 6], [8, 9]]`.

Each interval is looked at once, so the time is O(n), and the output needs O(n) space.

Both approaches give the same answer on every test. The three-part pass is the one to write in an interview, because it needs no sort.

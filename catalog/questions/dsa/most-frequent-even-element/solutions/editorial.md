## Sort the array and measure runs of even numbers

The copies of a number can be anywhere in the list, so we can't count them at a glance. And the most common number may be odd, which rules it out.

We could take each number and read the whole list to count it. For 2,000 numbers, that is up to 4 million reads, many of them for a number we counted before.

Sorting fixes the scattering. In a sorted copy, equal numbers stand side by side, so each number's copies form one run. The count is the length of that run.

The picture below measures the runs of the fourth example. Watch the two runs that tie, the first and the last.

<figure data-figure="runs"></figure>

We change the best only when a run is **longer** than the best so far. Smaller numbers come first in a sorted list. So on a tie the smaller number is already the best, and it stays. Writing `>=` would hand the tie to the larger number: `[6, 2]` would return 6 instead of 2.

If every number is odd, no run is ever measured. The best is still `-1`, which is what we must return.

Sorting takes O(n log n) time, and the walk after it takes O(n). The sorted copy takes O(n) space.

## Count frequencies with a map

Sorting puts the whole list in order, but we only wanted the counts. We can count without moving anything.

Keep one count for each even number. When we read an even number, we look up its count and add 1. A structure that finds a value by its key like this is a hash map. The key here is the number, and the value is its count.

The picture below reads the fourth example once. Each even number gets its own row of boxes.

<figure data-figure="counting"></figure>

Odd numbers never get a count, so a common one can't get in the way. In `[7, 7, 7, 2, 2]`, counting everything first would pick 7, and we would miss the 2.

Now go through the counts and keep the best. The numbers are no longer in sorted order, so the first one to reach the highest count may not be the smallest. The picture below shows this: 8 comes first, then 2 ties with it.

<figure data-figure="choosing"></figure>

A number becomes the best in two cases:

- its count is higher than the best count
- its count is equal, and the number is smaller

### Why it's correct

Every even number is counted in full, then compared with the best so far. A higher count always wins, and a tie always goes to the smaller number. So the order of the comparisons doesn't change the result.

If nothing was counted, there was no even number, and we return `-1`. Take care with `0`: it is even, so it is counted like any other. For `[0]` the answer is 0, not `-1`.

### Cost

Counting reads each of the `n` numbers once, and each lookup takes constant time on average. There are at most `n` different even numbers to compare after that. So the time is O(n). The map holds one count for each different even number, so the space is O(n).

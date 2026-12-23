## Try every mask and keep the distinct results

The hard part is the repeats. With two 4s in the list, taking the first one or the second one gives the same subset.

The simplest plan ignores that at first. Take or leave each value, in every possible way. For `n` values that is 2 × 2 × … = 2^n ways.

One number can hold a whole set of choices. Its binary digits say which positions to take, 1 for take and 0 for leave. Such a number is called a bitmask. Counting from 0 to 2^n - 1 goes through every way once.

Then deal with the repeats. Sort each subset, and put it in a set, which keeps equal items once. The picture below runs this on the first example. Watch for the crossed-out boxes.

<figure data-figure="all-choices"></figure>

Nothing is missed, because every choice is tried. But two of the eight subsets were built, sorted and thrown away. On ten equal values it is far worse: 1,024 are built and only 11 are kept.

There are 2^n subsets, and sorting one takes O(n log n). So the time is O(2^n × n log n). The set can hold 2^n subsets of up to `n` values, which is O(2^n × n) space.

## Sort, then build subsets with backtracking that skips repeats

The two 4s cause trouble only when they compete for the same place in a subset. So try each different value once in each place, and no repeat is ever built.

Build a subset one value at a time. Each place may take any value later in the list than the last one taken. Record the subset, go on from it, then take the value back out and try the next one. This is backtracking.

Sort the list first, so equal values are neighbours. Then a repeat is easy to spot: it equals the value just before it. Skip it, unless it is the first value tried in this place.

The picture below runs this on the same example. The tree has the same eight boxes. The brace under the list shows the choices for the place being filled.

<figure data-figure="cut-repeats"></figure>

### Why nothing is lost

Skipping the second 4 is safe because the first 4 was just tried in the same place. After the first 4, every later value is still available, the second 4 among them. So its branch already holds every subset the second 4 could start.

No subset comes up twice either. The values go in sorted order, and each place tries a value once. So there is only one path to each subset.

### The skip that goes too far

The code tests `i > start`, not `i > 0`. When `i` equals `start`, the value is the first one tried in this place. An equal value before it is already in the subset, so taking both is something new.

The picture below leaves that test out and runs on `[4, 4, 7]`. The two boxes filled red are real answers, and they are never built.

<figure data-figure="cut-too-much"></figure>

Forgetting to sort breaks the skip the other way. In `[3, 1, 3]` the two 3s are not neighbours, so neither is skipped and `[3]` comes out twice.

### Cost

When every value is different, there are 2^n subsets, and copying one takes up to `n` steps. So the time is O(n × 2^n), and the answer takes as much space. Sorting is small beside that. Besides the answer, the code keeps the sorted list, the current subset and the open calls, at most `n` deep. That is O(n) extra space.

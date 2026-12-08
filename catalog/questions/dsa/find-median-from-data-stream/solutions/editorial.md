## Sort the numbers on every median

Keep every number in a list. When the median is asked for, sort the list and read the middle. With an odd count the middle is one value. With an even count it is the average of the two middle values.

This is correct. But each `find_median` sorts again, which costs O(n log n) time. Over 50,000 calls, most of them on a long list, it is far too slow. O(n) space.

## Keep the list sorted

Keep the list in order from the start. Each new number goes into its place with a binary search, using `bisect.insort`. Then the median is read straight from the middle, in O(1) time.

The insert still shifts the numbers after it, so each `add_num` is O(n). But that shift is a fast block copy, so at 50,000 calls it stays quick. This is a fine answer to write under time pressure. It is not the best one.

## Two heaps

The median only depends on the two values at the boundary between the halves. Keep the smaller half in a max-heap, so its largest value is on top. Keep the larger half in a min-heap, so its smallest value is on top.

To add a number, push it into the smaller half, then move that half's largest value across to the larger half. This keeps every value in the smaller half no bigger than any value in the larger half. If the larger half is now bigger, move its smallest value back. The smaller half then has the same size as the larger half, or one more.

On the example `4, 7, -2, 10`:

| Add | Smaller half | Larger half | Median |
|---|---|---|---|
| 4 | 4 | | |
| 7 | 4 | 7 | 5.5 |
| -2 | -2, 4 | 7 | 4 |
| 10 | -2, 4 | 7, 10 | 5.5 |

Each add does a few heap operations, so it is O(log n) time. Each `find_median` only reads two tops, so it is O(1). The space is O(n).

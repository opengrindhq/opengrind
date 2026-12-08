## Sort, then swap neighbours

Sort the list from smallest to largest. Now swap the pairs at positions (1, 2), (3, 4), (5, 6), and so on. Each swap puts a smaller value before a larger one at the odd positions, and the sorted order keeps the even positions in place.

This works, but the sort costs O(n log n) time. The list can be up to 50,000 numbers, so this is fast enough, and it is a good first answer. Space is O(n) for the copy.

## One pass of local swaps

Walk through the list once, checking each neighbouring pair against the order its position needs. Even positions need the first value to be at most the second. Odd positions need the first value to be at least the second. When a pair is wrong, swap its two values.

Why does this stay right? A swap only changes the two values at that position. It makes the pair before it more comfortable, not less, so the pairs already checked stay correct. Time is O(n), with one pass and one comparison per pair. Space is O(n) for the copy, or O(1) if you change the list in place.

Take `3, 5, 2, 1, 6, 4`:

| Position | Needs | Pair checked | Swap? | List after |
|---|---|---|---|---|
| 0 | first at most second | 3, 5 | no | 3, 5, 2, 1, 6, 4 |
| 1 | first at least second | 5, 2 | no | 3, 5, 2, 1, 6, 4 |
| 2 | first at most second | 2, 1 | yes | 3, 5, 1, 2, 6, 4 |
| 3 | first at least second | 2, 6 | yes | 3, 5, 1, 6, 2, 4 |
| 4 | first at most second | 2, 4 | no | 3, 5, 1, 6, 2, 4 |

The result zigzags: 3 <= 5 >= 1 <= 6 >= 2 <= 4.

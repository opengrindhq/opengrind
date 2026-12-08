## Sort, then pick the ends

The first product should use the two largest values, and the second should use the two smallest. Sort the list, read the two largest values from the end and the two smallest from the front, and return the difference of their products. Sorting costs O(n log n) time, and the sorted copy uses O(n) space.

## Track the extremes in one pass

The same four values can be found without sorting. Walk the list once and keep the two largest values seen so far, and the two smallest. Each new value is compared against those four, and it either takes a slot or is ignored. At the end, the answer is the product of the largest two minus the product of the smallest two.

On the first example, `nums = [3, 9, 1, 4, 6]`:

| Value | Largest two (big1, big2) | Smallest two (small1, small2) |
|---|---|---|
| 3 | 3, (none) | 3, (none) |
| 9 | 9, 3 | 3, 9 |
| 1 | 9, 3 | 1, 3 |
| 4 | 9, 4 | 1, 3 |
| 6 | 9, 6 | 1, 3 |

The answer is `9 * 6 - 1 * 3 = 51`.

This takes one pass, so the time is O(n), and it needs only four stored values, so the space is O(1).

Two shortcuts are wrong. Taking the first two entries as the small pair ignores where the smallest values sit. Removing repeated values throws away a second copy that is allowed to fill a slot.

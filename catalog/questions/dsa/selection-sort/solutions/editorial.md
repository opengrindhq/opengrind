## Pick the smallest, every pass

The array has two parts: a sorted front, empty at the start, and an unsorted back holding everything else. Each pass looks at the whole back, finds its smallest value, and swaps that value into the first slot of the back. The front grows by one and the back shrinks by one.

After every pass the front holds the smallest values seen so far, in order, so the array is sorted once the back is used up. The last slot needs no pass of its own, because one value left is already in place.

Walk through `[5, 2, 9, 1, 5, 6]`:

| Pass | Slot filled | Smallest in back | Array after the swap |
|---|---|---|---|
| 1 | 0 | 1 at index 3 | [1, 2, 9, 5, 5, 6] |
| 2 | 1 | 2 at index 1 (already there) | [1, 2, 9, 5, 5, 6] |
| 3 | 2 | 5 at index 3 | [1, 2, 5, 9, 5, 6] |
| 4 | 3 | 5 at index 4 | [1, 2, 5, 5, 9, 6] |
| 5 | 4 | 6 at index 5 | [1, 2, 5, 5, 6, 9] |

Pass one compares against the five other values, pass two against four, and so on. That is about n times n minus 1 over 2 comparisons: O(n^2) time. Apart from one temporary for each swap, no extra memory is used: O(1) space.

With at most 100 values this is fast enough. It always scans the full back, even on a sorted array, so it does not get faster on easy input.

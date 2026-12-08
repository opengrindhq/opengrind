## Sort everything on every add

Keep every value; on each add, append, sort from largest to smallest, and return position k. O(n log n) per add.

## Keep a sorted list, insert with binary search

Sort the starting values once. On each add, binary-search the new value's place and insert it there; the answer is the k-th value from the end. O(log n) to find the place, O(n) to shift: O(n) per add.

## Max-heap of everything, pop k each time

Push every value into a max-heap. To answer, pop k times and push them back. O(k log n) per add, which only helps when k is small.

## Min-heap of the k largest

Keep only the k largest values in a min-heap. On each add: if the heap has fewer than k values, push; otherwise, if the new value beats the top, replace the top. The top is the answer.

On the first example, `k = 3`, starting with `[10, 4, 7]`:

| Call | Heap (k largest) | Returns |
|---|---|---|
| start | 4, 7, 10 | |
| add(5) | 5, 7, 10 | 5 |
| add(12) | 7, 10, 12 | 7 |
| add(3) | 7, 10, 12 | 7 |
| add(8) | 8, 10, 12 | 8 |

O(log k) per add and O(n log k) for the constructor; O(k) space.

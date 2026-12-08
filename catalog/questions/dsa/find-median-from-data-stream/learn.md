## Pattern

Keep the two halves of the data apart, and read their two edges.

## Key insight

The median depends only on the boundary between the smaller and larger half. If each half is kept in order, its largest and smallest values sit at the boundary, and two heaps keep both on top as numbers arrive.

## Questions that lead there

1. Write the simple version out loud. What does one median cost after 50,000 numbers?
2. Which numbers can change the answer? Do you need all of them in order?
3. If the list were split into a lower half and an upper half, which two values decide the median?
4. When a new number arrives, where should it go so the halves stay separate?
5. Which structure hands you the largest value of one half and the smallest of the other, quickly, after each change?
6. When the two halves differ in size, which one holds the middle?

## Traps

- **Balancing sizes only.** A new large number must be checked against the upper half. Let them run `trap-balance-only`.
- **Averaging with integer division.** The average of two middle values can be a half. Let them run `trap-int-average`.
- **Re-sorting on every query.** It gives the right answer, but it is too slow for the limits. Let them run `large-random-stream` and see the time.

## Prerequisites

- Heaps: a structure that gives its smallest (or largest) value quickly, with O(log n) insert and removal.
- The language's heap: `heapq` in Python (a min-heap only), `priority_queue` in C++, `PriorityQueue` in Java. JavaScript has none built in.
- Binary search on a sorted list, if you go for the sorted-insert idea first.

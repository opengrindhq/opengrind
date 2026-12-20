## Pattern

Two heaps: split the numbers at the middle into a lower half and an upper half, and keep only each half's edge ready to read.

## Key insight

The median only reads the one or two numbers at the middle. Keep the lower half in a max-heap and the upper half in a min-heap, and those numbers are always the two tops. Every new number goes into the lower half and its largest crosses up, so nothing below is ever bigger than anything above.

## Questions that lead there

1. Show `question`. What does each call ask, and what must the object remember between calls?
2. What is the plainest way to answer a median? Show `sort-each-time`, then step through it.
3. At the second median, which numbers were already sorted the call before? What does one median cost after 25,000 numbers?
4. Could you keep the order you already had? Show `sorted-list`, then step to `add_num(-2)`. Why did every other number move?
5. Step to the medians. How many numbers does each one read? So what do the other numbers need to be in?
6. Cut the sorted list at its middle. Which number of the lower half, and which of the upper half, can the median need?
7. Which structure hands you its largest number, or its smallest, after every change? Show `two-halves`, then step through it.
8. At `add_num(7)`, why must the lower half's largest cross up before anything else? What would go wrong if 7 stayed below? Show `balance-only-trap`, then step through it.
9. At `add_num(-2)`, why does a number come back down? Which half holds the extra number when the count is odd?
10. What do `add_num` and `find_median` cost now?

## Traps

- **Halves never compared.** Each number goes into the lower half and only the sizes are fixed. Let them run `trap-balance-only`.
- **Whole-number average.** The median of 3 and 8 is 5.5, not 5. Let them run `trap-int-average`.
- **Sorting on every median.** It is right but too slow. Let them run `large-random-stream` and see the time.
- **The wrong top.** A min-heap for the lower half puts its smallest on top. Ask which number of the lower half the median needs.

## Prerequisites

- A heap: a structure that keeps its smallest (or largest) item on top, and adds or removes an item in O(log n).
- Your language's heap: `heapq` in Python (`heappush_max` and `heappop_max` for a max-heap), `priority_queue` in C++, `PriorityQueue` in Java. JavaScript has none built in, so you write a small one.
- Binary search on a sorted list, for the sorted-list version.

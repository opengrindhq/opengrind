## Pattern

A fixed window that slides one place at a time, where each answer is the middle of the window's sorted order. Two heaps hold the two halves.

## Key insight

Only the numbers at the middle are ever read. Keep the smaller half with its largest on top and the larger half with its smallest on top. A number that left the window can stay inside a half until it reaches a top.

## Questions that lead there

1. Show `question`. What is the median of the first window? What do you do with two middles?
2. How would you answer every window with no cleverness at all? Show `every-window`, then step through it.
3. The window has four numbers. What happens if you return only one middle? Show `one-middle-trap`.
4. Go back to `every-window` and look at the grey cells. When the window moves, how many of its numbers really change?
5. So could one sorted copy be kept and repaired? Show `keep-sorted`, then step through it.
6. Finding the place is quick. What still costs up to `k` steps on every move?
7. Which numbers of the sorted window do we read? Do the others need to be in order?
8. Cut the window at its middle. From the smaller half, which number do you need? From the larger half?
9. What gives you the largest or the smallest of a group quickly, as numbers come and go?
10. The number that leaves may be deep in a half. What harm does it do there? Show `two-halves`, then step through it, and watch the 4.
11. After a move, one half may be one short. Which number can cross without breaking the split?

## Traps

- **Taking one middle value.** Ask: "What is the median of 2, 6, 4 and 8?" Let them run `even-window-mean`.
- **Still counting a number that has left.** Ask: "The window moved on. Is the 10 still part of the answer?" Let them run `leaving-value`.
- **Telling copies apart by value.** Ask: "Two copies of 5 are in a half and one leaves. How do you know which?" Let them run `repeated-values`.
- **Trusting the heap's own size.** It also counts numbers that left the window. Ask what else could count the live ones.
- **Adding the two middles in 32 bits.** In C++ and Java the sum overflows. Let them run `near-the-limits`.

## Prerequisites

- Sorting and binary search.
- Heaps: adding, removing the top, and reading the top.
- Sliding a fixed-size window across a list.

## Pattern

A set that is almost everything: one counter for the numbers never touched, and a heap of the exceptions.

## Key insight

Without any `add_back`, the numbers left are one unbroken run, so a counter holding its first number describes them all. A number that was put back is below that counter. So the smallest number in the set is the smallest one put back, when there is one, and the counter otherwise.

## Questions that lead there

1. Show `question`. What does each pop return? Why does the third one return 1 again?
2. Can you store the whole set? Suppose nobody ever calls `add_back`. What is left after three pops, and how little do you need to remember to describe it?
3. In `question`, 4 is added back before anything is taken out. Does that change the set? How can you tell from `next_free` alone?
4. Now a number below `next_free` is put back. Where do you keep it?
5. When a pop comes, can a number you put back be larger than one that never left? So where do you look first?
6. Show `scan-waiting`, then step through it. Which two `add_back` calls change nothing, and is it for the same reason?
7. The first pop after them looks at every number put back. Which one does it want? What structure keeps that one ready?
8. Show `smallest-in-front`, then step through it. What happens to the front when 1 joins 3? Why does `next_free` stay still when 1 and 3 come out?
9. What would a heap do if you put 3 in twice? Show `stored-twice-trap`, and stop before the last pop. What should it return?
10. You need to know which numbers are waiting. When a number leaves the heap, what else must change? Show `old-mark-trap`, then step through it.
11. What do the two calls cost now, and how much is stored?

## Traps

- **Storing a number that is already waiting.** Ask: "3 is waiting, and `add_back(3)` comes again. How many times will 3 come out?" Let them run `already-waiting-trap`.
- **Taking the largest number put back.** Python's heap keeps the smallest in front, but C++'s keeps the largest unless told otherwise. Let them run `trap-largest-back`.
- **Storing a number that never left.** Ask: "Nothing has been taken out, and `add_back(7)` is called. What should the first pop return?" Let them run `all-equal-adds`.
- **Leaving the mark on a number that came out.** Ask: "1 went back in and came out. Can it be put back again?" Let them run `stale-mark-trap`.

## Prerequisites

- A heap: a structure that keeps its smallest item in front, and adds an item or removes the smallest in O(log n).
- Your language's heap: `heapq` in Python, `priority_queue` with `greater<int>` in C++, `PriorityQueue` in Java. JavaScript has none built in, so you write a small one.
- A set for a quick "is it in there?" check.
- Keeping state in a class across several calls.

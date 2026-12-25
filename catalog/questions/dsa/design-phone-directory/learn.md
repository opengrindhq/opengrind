## Pattern

Hand out the smallest free item from a pool that changes: a counter for the items never used, and a min-heap of the items given back.

## Key insight

Numbers are first handed out in order, so the untouched ones are one unbroken run that starts at a counter. A released number was handed out before, so it is below that counter. So the smallest free number is the smallest released one, when there is one, and the counter otherwise.

## Questions that lead there

1. Show `question`. What does each call return? Why does `get` return 0 twice, and what does the last one return?
2. What is the least you need to store to answer `check`?
3. With only those flags, how does `get` find the smallest free number? Show `scan`, then step through it.
4. The directory has 10,000 numbers and all of them are taken. What does one `get` cost?
5. Suppose nobody ever releases a number. Which numbers are free after three gets, and how little do you need to remember to describe them?
6. Now a number is released. Can it be larger than one nobody has had yet? So where should `get` look first?
7. Several numbers are released, in any order. Which one do you want next? What structure keeps that one ready?
8. Show `two-sources`, then step through it. What happens to the front when 0 joins 2? Why does `fresh` stay still when 0 and 2 are handed out again?
9. In the same picture, 0 is released twice. What stops it from being stored twice?
10. What goes wrong without that? Show `stored-twice`, and stop before the second get after the releases. What should it return?
11. When exactly does `get` return -1? What do the three calls cost now?

## Traps

- **Storing a number that is already free.** Ask: "0 is released, and then released again. How many times can it be handed out?" Let them run `trap-double-release`.
- **Reusing the number released first.** Ask: "2 comes back, then 0. Which one is next?" A plain queue gives the wrong one. Let them run `release-mixed-order`.
- **Never reusing a released number.** Ask: "The counter has reached the end. Is every number taken?" Let them run `trap-reuse-released`.
- **Reporting a released number as taken.** Ask what the check call is about: now, or the past. Let them run `trap-check-after-release`.

## Prerequisites

- A heap: a structure that keeps its smallest item in front, and adds an item or removes the smallest in O(log n).
- Your language's heap: `heapq` in Python, `priority_queue` with `greater<int>` in C++, `PriorityQueue` in Java. JavaScript has none built in, so you write a small one.
- A list of flags, one per number.
- Keeping state in a class across several calls.

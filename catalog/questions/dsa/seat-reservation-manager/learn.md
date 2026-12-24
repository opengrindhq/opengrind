## Pattern

A heap of the seats that were given back, plus a counter for the seats nobody has taken yet.

## Key insight

New seats are handed out in order, so one counter stands for all of them. Every given-back seat was handed out before, so it is below that counter. The lowest free seat is the smallest given-back seat when there is one, and the counter otherwise.

## Questions that lead there

1. Show `question`. Which seat does each reserve get? Why does the reserve after `unreserve(1)` not get seat 4?
2. What is the plainest way to find the lowest free seat? Show `scan`, then step through it.
3. Step to the last reserve. How many seats did it check, and how many of those did the calls before it check too? What would filling 100,000 seats cost?
4. Look at the seats nobody has ever taken. Where in the row are they, always? How much do you need to store to know the lowest of them?
5. The other free seats were given back. Can one of those be higher than a seat nobody has taken? Why not?
6. So where should reserve look first, and when does it use the other place?
7. Seats come back in any order, and you only want the lowest. Which structure keeps that ready? Show `two-sources`, then step through it.
8. At `unreserve(3)`, why does the front of the heap stay at 1? Why does the counter stay at 4?
9. What if you reused the latest seat given back? Show `latest-first-trap`, and stop before its first wrong seat. Which seat should come out?
10. What if `unreserve` also moved the counter back? Show `rewind-trap`, then step through it.
11. What do `reserve` and `unreserve` cost now?

## Traps

- **Reusing the latest seat given back.** Ask: "Seat 1 comes back, then seat 3. Which one does a stack return?" Let them run `give-back-order-trap`.
- **Moving the counter back.** Ask: "Seat 2 goes into the heap and the counter goes back to 2. How many times can seat 2 now be handed out?" Let them run `rewind-trap`.
- **Reading an empty heap.** The first reserve comes before any seat is given back. Let them run `example-1`.
- **A max-heap by default.** C++'s `priority_queue` keeps its largest in front, so the highest given-back seat comes out. Let them run `give-back-lowest`.

## Prerequisites

- A heap: a structure that keeps its smallest item in front, and adds an item or removes the smallest in O(log n).
- Your language's heap: `heapq` in Python, `priority_queue` with `greater<int>` in C++, `PriorityQueue` in Java. JavaScript has none built in, so you write a small one.
- Keeping state in a class across several calls.

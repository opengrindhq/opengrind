## Pattern

A min-heap of size k. Keep only the values that can still be the answer, with the answer itself on top.

## Key insight

Nothing ever leaves the stream. So once k other values are at least as big as a value, it can never be in place k again. Keep only the k largest values so far. The smallest of them is the answer, and the bar a new value must beat.

## Questions that lead there

1. Show `question`. After `add(5)`, what are the values from largest to smallest, and which is in place 3?
2. What is the plainest way to answer every call? Show `sort-each-time`, then step through it.
3. At `add(12)`, which values were already in order? What does one call cost with 10,000 values stored?
4. Could you keep the order you already had? Show `sorted-list`, then step to `add(3)`. Why did every other value move?
5. Which values does an answer really depend on? Show `pop-and-return`, then step through it. How many values does each call take out, and why must they go back?
6. After `add(5)`, how many values are bigger than 4? Could any later call return 4?
7. So which values are worth keeping? Of those, which one is the answer?
8. Which structure hands you its smallest value at once, and lets you replace it cheaply? Show `rising-bar`, then step until the heap is full.
9. Step to `add(5)` and `add(3)`. What decides whether a new value gets in? Why is it safe to forget the others?
10. Why can the bar never go down?
11. What does each `add` cost now, and how much do you store?

## Traps

- **Dropping repeats.** Every arrival takes its own place. Let them run `trap-repeats-count`.
- **Not trimming the starting values to k.** Ask how many values the heap holds after the constructor. Let them run `trap-untrimmed-start`.
- **A max-heap capped at k.** Taking off its top throws away the largest. Let them run `trap-pops-largest`.
- **Remembering only the answer.** When it is beaten, the next answer may be a value you didn't keep. Let them run `trap-new-value-not-answer`.
- **Comparing before the heap is full.** With k - 1 starting values, the first new one must go in, however small. Let them run `edge-one-short`.

## Prerequisites

- Sorting and what it costs, and binary search on a sorted list.
- A heap: it keeps its smallest (or largest) value on top, and adds or removes one in O(log n).
- Your language's heap: `heapq` in Python, `priority_queue` in C++, `PriorityQueue` in Java. JavaScript has none built in, so you write a small one.

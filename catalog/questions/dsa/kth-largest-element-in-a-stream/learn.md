## Pattern

Keep only the top k in a min-heap, so the answer is always on top.

## Key insight

The answer never goes down, so a value below it can never matter again. Only the k largest values are worth keeping, and the answer is the smallest of them, which a min-heap keeps on top.

## Questions that lead there

1. What's the simplest thing that works? What does each add cost?
2. When a new value arrives, which of the stored values could ever be the answer again?
3. So how many values do you actually need to keep?
4. Among those, which one is the answer? What structure hands you that one quickly?
5. What happens to the heap when a value arrives that's smaller than the answer?

## Traps

- **Dropping repeats.** Every arrival takes its own place. Let them run `trap-repeats-count`.
- **Not trimming the starting values to k.** Let them run `trap-untrimmed-start`.
- **A max-heap capped at k.** Popping its top throws away the largest. Let them run `trap-pops-largest`.
- **Remembering only the answer.** Let them run `trap-new-value-not-answer`.
- **Fewer than k values at the start.** Don't replace the top until the heap holds k. Ask what happens with k - 1 starting values.

## Prerequisites

- What a heap gives you: the smallest (or largest) in O(1), push and pop in O(log n).
- The language's heap: `heapq` in Python, `priority_queue` in C++, `PriorityQueue` in Java; JavaScript has none built in.

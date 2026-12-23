## Pattern

A sweep over sorted queries, with a min-heap of the intervals that have started. Knowing every query up front, and so being free to reorder them, is often called answering them offline.

## Key insight

When the queries only go up, an interval that ended before the current one can never contain a later one. So order the started intervals by size in a heap, and pop the front until it is still open. That front is the answer.

## Questions that lead there

1. Show `question`. Which intervals contain the query 5, and what size does the smallest one have?
2. How would you answer one query with no cleverness? Show `every-check`, then step through it. What do the grey rows say?
3. How many checks is that for 100,000 intervals and 100,000 queries?
4. Do we have to answer the queries in the order they came? What order would help?
5. Show `ended` up to the current query. Where are all the queries still to come? Which intervals can reach them? Now show the ended intervals.
6. Among the intervals that have started, which one do you want to reach quickly? What keeps the smallest in front?
7. Show `sweep`, then step through it. At query 6, one interval in the heap has already ended. Why does it do no harm?
8. At query 10, the front has ended. After popping it, can you trust the new front?
9. The queries were answered in sorted order. How does each answer get back to its own place?

## Traps

- **Keeping ended intervals.** The heap's front has a small size but ended before the query. Ask: "Does the front still contain this query?" Let them run `expired-interval`.
- **Popping only once.** Ask how many ended intervals can be in front, one after another. Let them run `two-expired`.
- **Keeping the largest size.** Ask which size the question wants when one interval lies inside another. Let them run `nested-smallest-wins`.
- **Losing the original order.** The answers come back in sorted order of the queries. Ask what order the caller expects. Let them run `unsorted-queries`.

## Prerequisites

- Sorting pairs, and sorting positions by the value they point to.
- Heaps (priority queues): push, look at the front, and pop.
- A pointer that only moves forward over a sorted list.

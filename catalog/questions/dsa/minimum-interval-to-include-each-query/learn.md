## Pattern

Offline range queries: many intervals and many points. Sort both, then move through the points while keeping track of the intervals that are still open.

## Key insight

Once the queries go up, an interval that has ended before the current query can never help a later one. Among the intervals still open, the smallest size is the answer. Keep the open ones where the smallest is easy to reach, and drop ended ones from the top as you go.

## Questions that lead there

1. To answer one query, you could check every interval. How many checks is that with 100,000 intervals and 100,000 queries?
2. Which intervals could contain the query 5? Does that set change when the next query is 6?
3. If the queries only go up, is there an interval that stops mattering for good? When does that happen?
4. Suppose several intervals are open at once. Which one do you want, and can you find it without looking at all of them?
5. An interval has ended, but it is buried below other intervals. Does it still affect the answer you return?
6. You handled the queries in a different order from the input. What does the caller expect back?

## Traps

- **Keeping the ended interval.** The candidate never removes an interval after its right end has passed. Ask: does this interval still cover the current query? Let them run `expired-interval`.
- **Clearing only one ended interval.** The candidate removes the top once and stops. Ask how many ended intervals can sit on top at the same time. Let them run `two-expired`.
- **Keeping the largest size.** The candidate tracks the widest open interval. Ask which size the statement asks for. Let them run `nested-smallest-wins`.
- **Losing the original order.** The candidate answers the queries after sorting and returns the answers in sorted order. Ask what order the output must follow. Let them run `unsorted-queries`.

## Prerequisites

- Sorting pairs, and sorting indices by a key.
- Heaps (priority queues): push, peek and pop.
- A single forward scan over sorted data, with a pointer that only moves one way.

## Pattern

Keep a record for each key that can change, and answer questions about the whole set without rescanning it.

## Key insight

Each correction makes one old record wrong. Rather than remove that record from the extremes straight away, leave it in the heaps and check it only when it reaches the top. The latest price needs only the largest timestamp seen, which an update can keep up to date in constant time.

## Questions that lead there

1. When a correction arrives, what does the old price still do in your structures?
2. Which timestamp decides the current price? Does the order of the calls decide it?
3. What does a running highest forget when its price is corrected?
4. What would a query cost if you looked at every record each time, at 100,000 calls?
5. Which structure hands you the largest or the smallest item quickly? What would you have to remove from it when a record changes?

## Traps

- **Keeping running extremes.** Ask: "What happens to the highest price if it is later corrected to something lower?" Let them run `correct-to-lower-max`.
- **Reporting the last price as the current one.** Ask: "Does current depend on the time, or on the order of the calls?" Let them run `older-timestamp-last-call`.

## Prerequisites

- Hash maps (dictionaries) with fast lookup by key.
- Priority queues (heaps): pushing, and reading the top.
- Why a value left in a structure can be skipped when it is read, instead of removed when it changes.

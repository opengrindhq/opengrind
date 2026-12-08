## Pattern

Several sorted lists read in step, where the smallest front value tells you what can be dropped.

## Key insight

If the three front values are not all equal, the smallest of them can't be in all three lists. Every list holding that value can step forward for good. The other lists stay put, because they may still reach the next shared value.

## Questions that lead there

1. What is the cost of checking every combination of one value from each list?
2. Look at the three front values. Can the smallest one be shared?
3. If it can't, what does that tell you about the list it sits in?
4. Which lists should move, and which should wait?
5. When all three fronts match, what do you do next?
6. When can you stop?

## Traps

- **Stopping at the first shared value.** Ask what happens after you record a match. Let them run `two-common`.
- **Moving the lists with the largest front.** Ask which front value can still be shared. Let them run `max-advance-trap`.
- **Forgetting the third list.** Ask whether a value shared by two lists is enough. Let them run `subset`.

## Prerequisites

- Reading two sorted lists side by side with two positions.
- Saying why a step is safe, at least informally.

## Pattern

A queue of events in time order, where only a recent stretch counts. New events join the back, and old ones leave from the front for good. This is a sliding window over time.

## Key insight

Queries never go back in time, so a hit that is too old now is too old forever. Hits arrive in time order, so the oldest one is always at the front. Drop from the front until the front is new enough. What is left is the answer.

## Questions that lead there

1. Show `question`. For the last query, which hits count, and why don't the two at second 200?
2. Can the answer change when no new hit arrives? What must we store to notice that?
3. How would you answer a query with no cleverness at all? Show `recount`, then step through it.
4. In the last query, which hits were checked for nothing? Could a later query ever count them?
5. So what can we do with a hit once it is too old?
6. In the row of stored hits, where are the old ones always found, and why?
7. Show `drop-old`, then step through it. When a query finds the front is new enough, why can it stop there?
8. After the old hits are gone, how do we get the count?
9. One query can drop many hits. How many times can each hit be dropped over the whole run?

## Traps

- **Counting the hit exactly 300 seconds old.** Ask at which second a hit at 1 stops counting. Let them run `boundary-expiry`.
- **Splitting time into fixed blocks.** The last 300 seconds can cross the edge of a block. Let them run `across-bucket-edge`.
- **Storing each second only once.** Several hits can share a second, and each one counts. Let them run `same-second-burst`.
- **Looking at the front of an empty queue.** Every hit may have been dropped, or none recorded yet. Let them run `wide-gap`.

## Prerequisites

- A queue: add at the back, remove from the front.
- Spreading cost over many calls: work done once per item stays small overall.

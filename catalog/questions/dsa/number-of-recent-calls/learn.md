## Pattern

A queue of events in time order, where only a recent stretch counts. New requests join the back, and old ones leave from the front for good. This is a sliding window over time.

## Key insight

Times only grow, so the start of the range never moves back. A request that is too old now is too old forever, and the oldest one kept is always at the front. Drop from the front until the front is in range. What is left is the answer.

## Questions that lead there

1. Show `question`. For the last ping, which requests count, and why does the one at 2600 count too?
2. When a new request arrives, can the answer stay the same or go down? What must we store to notice that?
3. How would you answer a ping with no cleverness at all? Show `recount`, then step through it.
4. In the last ping, which requests were checked for nothing? Could a later ping ever count them?
5. In the stored row, where are the old requests always found, and why?
6. If you know how many are old, how do you get the count? Show `split`, then step through it.
7. Do we need to keep the old ones at all?
8. Show `drop-old`, then step through it. When the front is in range, why can the ping stop there?
9. One ping can drop many requests. How many times can each request be dropped over the whole run?

## Traps

- **Never letting requests expire.** Ask whether a request from long ago should still count. Let them run `just-expired`.
- **Dropping only one old request per ping.** Ask how many can become too old after a quiet gap. Let them run `many-in-window`.
- **Leaving out the edge.** Ask whether a request exactly 3000 milliseconds old is in the range. Let them run `inclusive-start`.

## Prerequisites

- A queue: add at the back, remove from the front.
- Spreading cost over many calls: work done once per item stays small overall.

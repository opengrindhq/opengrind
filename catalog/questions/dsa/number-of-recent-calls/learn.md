## Pattern

A sliding window over a stream of times, kept as a queue where the oldest entries leave from the front.

## Key insight

Times only grow. A request that is more than 3000 milliseconds older than the latest ping is also too old for every later ping, so it never counts again. The expired requests are always the oldest, so they sit at the front of the queue and can be dropped there.

## Questions that lead there

1. For a ping at time t, what exactly is the range that counts?
2. Since times only increase, can a request ever come back into the range?
3. If requests can only leave from one end, which end is it?
4. How do you know when the oldest request has expired?
5. What is the answer once the expired requests are gone?
6. What does keeping every request cost you over a long run of pings?

## Traps

- **Never letting requests expire.** Ask whether a request from long ago should still count. Let them run `just-expired`.
- **Dropping only one expired request per ping.** Ask how many requests can expire after a long quiet gap. Let them run `many-in-window`.
- **Excluding the edge.** Ask whether a request exactly 3000 milliseconds old is inside the range. Let them run `inclusive-start`.

## Prerequisites

- Queues, and what removing from the front of one means.
- Why a stream that only grows lets you drop from one end safely.

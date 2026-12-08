## Pattern

A rate limit per key. Each key has its own timer, and you only need its most recent event.

## Key insight

The newest print of a message is the only one that matters, because any later print must come after it. So each message needs one stored time, and a table from message to time answers every call with one lookup.

## Questions that lead there

1. For one message, what do you need to remember about its earlier prints?
2. If you scan every earlier print on each call, how does the work grow?
3. Does one message's print ever affect a different message?
4. Is a message allowed again at exactly 10 seconds later, or only after that?
5. When a message is held back, should its recorded time change?

## Traps

- **Waiting for more than 10 seconds.** The rule allows the print at exactly 10 seconds. Let them run `exact-gap`.
- **One clock for every message.** Each message has its own limit. Let them run `independent-messages`.
- **Same timestamp, same message.** A second call in the same second is held back. Let them run `shared-timestamp`.

## Prerequisites

- Hash maps: find a value by key in one step.
- Reading a rule carefully for its exact boundary.

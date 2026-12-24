## Pattern

A rate limit for each key. Each key has its own wait, and one stored time per key is enough to check it, in a hash map.

## Key insight

Only the last print of a message matters. If it is 10 seconds old or more, every earlier print is older still and can't block anything. So one lookup and one subtraction answer each call.

## Questions that lead there

1. Show `question`. The first call prints. Which of the other calls should print, and why?
2. `foo` at 6 is held back. Does that change when `foo` can print again?
3. How would you answer a call with no cleverness at all? Show `read-all`, then step through it.
4. In the last call, which prints were read for nothing? Could a later call ever need the print of `foo` at 0?
5. For one message, which of its prints blocks it the longest?
6. So what is the least we can store for each message?
7. Show `last-only`, then step through it. When does the stored time change, and when does it stay?
8. `foo` at 10 lands just past the blue cells. What is the gap there, and does it print?
9. How do we find one message's stored time without reading all of them?

## Traps

- **Waiting for more than 10 seconds.** Ask what the gap is between 100 and 110. Let them run `exact-gap`.
- **One stored time for the whole logger.** Ask whether printing one message should hold back another. Let them run `independent-messages`.
- **Storing the time of a held-back call.** Ask which second foo waits from after the call at 6. Let them run `example-4`.
- **Treating second 0 as "never printed".** Ask what is stored after a print at 0. Let them run `example-4`: foo at 6 must be held back.

## Prerequisites

- Hash maps: find the value for a key in one step on average.
- Reading a rule for its exact edge: less than 10, or at most 10.

## Pattern

Build a cheapest-cost table over the stations, where each station's value is the best over all earlier stations.

## Key insight

Every ticket goes forward, so once the cheapest cost to each earlier station is known, the cheapest cost to a station is the best of those plus one ticket into it. A station's answer never changes after it is computed, so one pass over the stations is enough.

## Questions that lead there

1. If you may skip stations, how many different trips reach the last station?
2. If you knew the cheapest cost to every station before j, how would you get the cheapest cost to j?
3. Must the last ticket of a trip start at the station just before its end?
4. In what order can you fill in the table so that each station's inputs are ready?

## Traps

- **Stepping one station at a time.** Ask whether one long ticket can ever be cheaper than several short ones. Let them run `direct-beats-steps`.
- **Always taking the cheapest next ticket.** Ask what a cheap first ticket does to the options after it. Let them run `greedy-trap`.

## Prerequisites

- Reading a two-dimensional array by row and column.
- Thinking of a trip as a sequence of choices, where each choice depends on the ones before it.

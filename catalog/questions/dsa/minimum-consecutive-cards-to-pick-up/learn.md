## Pattern

One pass over the cards, looking up where each value was last seen.

## Key insight

Among all runs that end at one card, the shortest with a pair using that card starts at the nearest earlier card with the same value. So one stored position for each value, the last one, is enough.

## Questions that lead there

1. Show `question`. Which values repeat, and how many cards does each pair need?
2. How would you find the shortest run with no cleverness at all?
3. Show `each-start`, then step through it. Why can a walk stop at the first repeat?
4. How many cards do the walks read when 100,000 cards are all different?
5. Now stand on one card and make it the end of the run. Where could the run start?
6. Show `nearest-copy` up to the older copy. Is there a better place to start? Then show the nearest one.
7. So what do you need to remember about each value as you walk?
8. Show `last-copy`, then step through it. At position 4, the run is too long to help. Why do we still write down the new position?
9. A lookup finds nothing. Why can we forget every run that ends at that card?
10. The two cards are at positions 1 and 3. How many cards is that run?

## Traps

- **Remembering the first copy.** Ask: "Which earlier copy is closest to the card at the end?" Let them run `first-copy-trap`.
- **Looking only at neighbours.** Ask: "Must the two matching cards sit side by side?" Let them run `adjacent-trap`.
- **Forgetting the plus one.** Ask: "How many cards lie from position 0 to position 1, both included?" Let them run `two-nines`.
- **Walking from every start on a long list.** Ask how far each walk goes when no value repeats. Let them run `distinct-big`.

## Prerequisites

- Lists and a single pass over them.
- Reading a dictionary or map by key, and what a lookup costs.
- Counting the items from one position to another, both included.

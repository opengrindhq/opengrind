## Pattern

Track the busiest moment as things are added. Each new booking can only raise the answer, and the busiest moment always begins where some booking begins.

## Key insight

Turn each booking into a +1 at its start and a -1 at its end. Sorted in time order, a running total gives the overlap at every moment, and its largest value is the answer. Ends go before starts at the same time, so spans that only meet don't stack.

## Questions that lead there

1. What's the simplest way to get the busiest moment after each booking? What does it cost?
2. Between two start times, can the number of overlapping bookings go up?
3. So where can the busiest moment be? What does that let you check?
4. How could you get the overlap at every moment in one pass, without counting each one again?
5. When two spans meet exactly at one time, should they count as overlapping? Which change has to come first?

## Traps

- **Starts before ends at a tie.** Spans that only meet start counting as overlapping. Let them run `back-to-back-chain`.
- **Only checking the new start.** The busiest moment can be inside the new span. Let them run `earlier-inside`.
- **Forgetting the answer is over the whole calendar.** An earlier peak can be higher than anything the new span sees. Let them run `earlier-peak-stands`.

## Prerequisites

- Sorting a list of pairs, and how the language orders them.
- The idea of a running total, and what it means to add and subtract along a timeline.

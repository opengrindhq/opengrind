## Pattern

Turn every train into two events, an arrival and a departure, and track how many trains are at the station at once.

## Key insight

The answer is the most trains at the station at one moment. The count changes only at arrivals and departures, so walking through those in time order finds the peak. When an arrival and a departure share a time, the arrival counts first, because the train leaving still holds its platform that minute.

## Questions that lead there

1. For one train, which other trains would force it to need its own platform?
2. Can the answer ever be more than the number of trains at the station at one moment? Why not?
3. When does the count go up, and when does it go down?
4. If you had the arrival times in one list and the departure times in another, what happens as you walk through both in order?
5. What should happen when a train leaves at the same minute another arrives?
6. Where in that walk do you read off the answer?

## Traps

- **Letting a departure go first.** Ask: "Can the train leaving at 1000 hand its platform to the one arriving at 1000?" Let them run `touching-trap`.
- **Counting only the arrivals in one minute.** Ask: "Where is the first train when the third one arrives?" Let them run `long-stays-trap`.

## Prerequisites

- Sorting a list.
- Walking two sorted lists together.
- Tracking a running total and its largest value.

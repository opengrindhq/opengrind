## Pattern

The earliest arrival from one point to another, where a wait before each road depends on the clock: Dijkstra's algorithm, with each arrival rounded up to the junction's next multiple.

## Key insight

Arriving earlier at a junction never means leaving later. The vehicle leaves at the first multiple of the period at or after its arrival, and that time never drops as the arrival grows. So the earliest arrival is the only one worth keeping. Among the junctions not settled yet, the smallest time is final. Every road from a settled junction has been tried already, so a better way in would have to pass a junction not settled yet, reached at that time or later.

## Questions that lead there

1. Show `question`. The vehicle reaches junction 1 at time 5. When can it leave?
2. Show `ignore-waits`, then step through it. At which step does the search do something the vehicle can't?
3. How do you work out the first multiple of a period at or after a given time?
4. Show `next-departure`, one part at a time. Could a later arrival ever leave sooner? So how many arrival times must you keep for each junction?
5. Show `passes`, then step through the first pass. Why does road 0–3 change nothing?
6. Step through the second pass. What did those four tries tell us? How many passes could a long line of junctions need, if its roads were listed in a bad order?
7. Among the junctions with a time but not settled yet, which time can never get better? Why?
8. What hands you the smallest time without a scan? Show `settle`, then step through it.
9. Junction 3 gets 20 at the first step. Why can't the search stop there?

## Traps

- **Waiting when already on a multiple.** Ask: "What if the vehicle arrives exactly on a multiple?" Let them run `exact-green-trap`.
- **Ignoring the periods.** Ask: "What does the clock say at junction 1, and may the vehicle leave then?" Let them run `wait-trap`.
- **Taking the route with the fewest roads.** Ask: "Is the route with the fewest roads always the quickest?" Let them run `fewest-roads-trap`.
- **Stopping when the destination first gets a time.** Ask what the search would return on `example-1`: 20, not 9.

## Prerequisites

- A graph stored as a list of roads for each junction.
- A min-heap: putting an item in, and taking the smallest out.
- Integer division, and rounding up to a multiple.

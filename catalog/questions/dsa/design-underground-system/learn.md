## Pattern

A stream of events that each finish a record, and a query that only needs a summary of the finished records for one key.

## Key insight

A trip only matters to later questions through its duration and its ordered pair of stations. Once a trip finishes, you can add it to a running total and a count for that pair, and throw the trip itself away. A query is then one division.

## Questions that lead there

1. What does the system have to remember about a rider between tap-in and tap-out?
2. When a trip ends, which parts of it can a later query ever use?
3. If two trips share a start and an end station, what does a query about them need from each?
4. Do the two directions of a pair share a total? Why or why not?
5. How much work does a query do if it has to scan every trip, and can you avoid that?

## Traps

- **Mixing directions.** The trip from B to A must not change the answer for A to B. Let them run `both-ways`.
- **Cutting the average to a whole number.** A query can have a fraction. Ask what the answer should look like when the total does not divide evenly. Let them run `uneven-split`.
- **Keeping the first tap-in.** A rider can ride again, so the newest tap-in has to replace the old one. Ask what time a second trip should start from. Let them run `rider-repeats`.

## Prerequisites

- Maps keyed by an id or a pair of values.
- Keeping a sum and a count so an average can be taken later.
- Reading a list of method calls in order and keeping state between them.

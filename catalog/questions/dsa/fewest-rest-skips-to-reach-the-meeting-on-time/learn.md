## Pattern

Dynamic programming over the roads, keeping one best value for each number of skips used.

## Key insight

Of all trips that drove the same roads with the same number of skips, only the one with the earliest clock matters. Leaving earlier never makes you arrive later.

## Questions that lead there

1. Show `question`. When does a rest cost you time, and when is it free?
2. Fractions of an hour are awkward. If one tick is the time to drive one kilometre, how long is a road? How long is an hour?
3. How would you find the answer with no cleverness at all? Show `tries`, then step through it.
4. Look at the two orange boxes. What is the same about them?
5. How many trips is that for 1,000 roads?
6. Two trips have driven the same roads and skipped one rest each. One clock says 5, the other 4. Can the later one ever win?
7. So after each road, what is worth writing down for each number of skips?
8. From one box, where do resting and skipping lead? Show `clocks`, then step through it. Stop where 4 replaces 5.
9. In the last row, which box is the answer?

## Traps

- **Skipping the first rests first.** Ask: "Does every rest make you wait?" Let them run `trap-early-skip`.
- **Charging a full hour for a free rest.** Ask what the clock shows after a road that ends exactly on the hour. Let them run `whole-hours-on-time`.
- **Rounding each road on its own.** After a skip, the next rest depends on the clock, not on that one road. Let them run `example-3`.
- **Using decimals for the clock.** Try roads 6, 7, 5 at speed 3 with 6 hours. The answer is 1, and adding decimals gives -1.

## Prerequisites

- Recursion over a list, one choice at a time.
- Filling a row of values from the row before it.
- Rounding an integer up to a multiple of another.

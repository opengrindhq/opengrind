## Pattern

Count each skipped item once, and keep a pointer from every counted item to the next one still uncounted. This is union-find along a line.

## Key insight

A city saves one road the first time a road skips it, and nothing after that. Roads never cross, so one trip can skip every marked city. The answer is `n - 1` minus the number of marked cities.

## Questions that lead there

1. Show `question`. How many roads does the trip take before any new road? And after each one?
2. How would you get the answers with no cleverness at all? Show `recompute`, then step through it.
3. How much of each row changed? How many numbers is that for 100,000 cities and 100,000 queries?
4. One road goes from `u` to `v`. Which cities does it skip, and how many roads does that save?
5. So can we subtract that for every road? Show `twice`, then step through it.
6. When does skipping a city save something, and when does it save nothing?
7. Now each city is marked once. How could a long road get past marked cities without looking at each one? Show `mark-once`, then step through it.
8. Many roads lie under one long road. What does each of them have to walk through? Show `hops`, then step through it.
9. Why can one trip skip every marked city? What if two roads crossed?

## Traps

- **Subtracting for every road.** Ask: "Was that city still on the trip?" Let them run `nested-roads`.
- **Counting without moving the pointer.** Ask: "The next road passes this city too. What tells it the city is done?" Let them run `nested-roads`.
- **Marking the road's own end.** Ask: "Does the trip still stop at the city where the road lands?" Let them run `single-road-middle`.
- **Looking only at the newest road.** Ask: "What did the earlier roads save?" Let them run `two-separate`.
- **Checking every city under each road.** Ask how many cities that is when long roads lie inside one another. Let them run `large-nested` in Python, where it runs out of time. A fast compiled loop can still pass, so ask for the count too.
- **Following the pointers without shortening them.** Ask what the chain looks like after one very long road. Let them run `large-nested`.

## Prerequisites

- Arrays that hold positions in the same array.
- Counting total work over a whole run, not only for one query.

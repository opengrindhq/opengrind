## Pattern

Slide a window to find each matching run, then keep the shortest run seen so far and pair it with runs that come after it.

## Key insight

Positive values make each matching run unique for its end index. A run can only be paired with a run that finishes before it starts, so one running best is enough.

## Questions that lead there

1. List every run that adds up to the target in a small example. Which pairs can you use together?
2. What is the cheapest way to check all pairs? How many pairs is that for 100,000 values?
3. For one run, which earlier runs could partner with it? Is there one best choice among them?
4. Once you have the best run that finishes before index s, do you need the others?
5. What do you need to know about the array so that a window can move forward without missing a match?

## Traps

- **Taking the first run that finishes.** It can be long. Let them run `greedy-trap`.
- **Pairing a run with itself.** The best run so far may be the same run. Let them run `overlap-trap`.

## Prerequisites

- Sliding windows over positive values.
- Prefix thinking: what is known before an index, and what is known after it.

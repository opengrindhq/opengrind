## Pattern

Count the ways to build a result one step at a time, where each step's choices come from a window of the step before.

## Key insight

Add the largest number at the end of an arrangement of the smaller ones. It creates between 0 and size minus 1 new pairs, so each count is a window of the row before. The windows slide, so a running total gives each one quickly.

## Questions that lead there

1. Count the arrangements by hand for n = 2 and n = 3. What do you notice about the counts?
2. Where can the largest number sit, and how many pairs does it add in each spot?
3. So how many old counts go into a new count? Which ones?
4. What happens to that set of old counts when you move to the next target?
5. How could you get each set without adding it up from scratch?

## Traps

- **Reaching too far back.** Ask: "How many pairs can the newest number create at most?" Let them run `two-numbers-two-pairs`.
- **Counting at most k.** Ask whether the question wants exactly k. Let them run `three-numbers-one-pair`.
- **Forgetting the modulus.** Ask: "How big does the count get for 1000 numbers?" Let them run `max-corner`.

## Prerequisites

- Counting arrangements with a simple recurrence.
- Prefix sums, at least informally.
- Modular arithmetic.

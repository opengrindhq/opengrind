## Pattern

Count pairs of positions that share a running total, after turning each value into a step.

## Key insight

Give each 1 a step of +1 and each 0 a step of -1. A stretch is balanced exactly when the running total is the same at both of its ends. So every pair of positions with the same total marks one balanced subarray, and you can count those pairs as you walk.

## Questions that lead there

1. How many subarrays does a 5000-element array have, and what would checking each one cost?
2. If you add up the steps across a balanced stretch, what do you get?
3. If two positions have the same total, what does the stretch between them add up to?
4. As you walk, how many earlier positions share the current total? Could you know that without looking at all of them?
5. What do you need to remember about earlier totals to answer that?

## Traps

- **Forgetting the empty start.** A balanced subarray that begins at the first element only shows up if the total before anything is counted. Ask what the total is before the first element. Let them run `pair-whole`.
- **Counting one match per position.** A total seen three times makes three pairs, not one. Ask how many earlier positions share the total. Let them run `alternating-six`.
- **Giving 0 and 1 the same step.** If both push the total up, the total never repeats here. Let them run `zeros-then-ones`.

## Prerequisites

- Running totals over an array.
- Hash maps for counting how often a key appears.

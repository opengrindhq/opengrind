## Pattern

Turn a question about a run into a question about two positions, by keeping a running total and remembering where each value of it first appeared.

## Key insight

Two running totals with the same remainder differ by a multiple of k. That difference is exactly the sum of the values between the two positions. So a run with a multiple-of-k sum exists whenever a remainder repeats far enough apart.

## Questions that lead there

1. How many runs are there in an array of 100,000 values? Can you check them all?
2. If you add the values up one by one, what does the running total look like after a run has been removed from the front?
3. When do two running totals leave the same remainder after dividing by k? What does their difference tell you?
4. Which position should you remember for each remainder: the earliest or the latest? Why?
5. What must the map contain before any value is read, so that a run starting at the very first value is found?

## Traps

- **Counting a single value.** Ask: "Does a run of one value count?" Let them run `single-value-trap`.
- **Checking only neighbours.** Ask: "Could three values add up where no two do?" Let them run `whole-run-trap`.
- **Missing the first run.** Ask what the map holds before the first value. Let them run `zero-pair`.

## Prerequisites

- Running totals, and what a difference of two totals means.
- Remainders and modulo arithmetic.
- Hash maps: check for a key, store a key.

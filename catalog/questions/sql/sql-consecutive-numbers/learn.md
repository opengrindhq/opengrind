## Pattern

Finding runs of equal values in a sequence, where the run must have no missing steps.

## Key insight

A run is consecutive only when the numbers go up by exactly one. Any missing number, or any other value between, breaks the run. So a count of rows with the same value is not enough. You must check that the numbers themselves are unbroken.

## Questions that lead there

1. In the example, which headcounts hold the same passenger count in a row? List their head_ids.
2. Look at head_id 4 in the example. What is its passenger count, and does it break any run?
3. Suppose a count of 6 shows up at head_ids 1, 2 and 4. Is that three in a row? Why or why not?
4. If the same count appears in two separate stretches, how many answer rows does it earn?
5. How would you tell, for each row, which unbroken stretch of that count it belongs to?
6. Once rows share a stretch, how many rows must a stretch have to qualify?
7. What do you return for each qualifying stretch, and how do you keep the same count from appearing twice?

## Traps

- **Counting rows per count.** They count how many rows carry each value and stop there. Ask: "Does a count that appears three times really make three in a row?" Run `three-with-id-gap`.
- **Forgetting the missing numbers.** They read the rows in order and never check head_id. Ask: "What happens to the stretch when a number is missing in the middle?" Run `three-with-id-gap`.
- **Returning overlapping triples.** They match every starting row, so a longer run comes back more than once. Ask: "How many triples does a run of four contain?" Run `four-in-a-row`.
- **Returning a count once per run.** A count with two runs comes back twice. Ask: "In `two-runs-of-one-value`, the count 4 has two separate runs. How many answer rows should it earn, and why?" Run `two-runs-of-one-value`.

## Prerequisites

- Filtering rows with WHERE and a comparison.
- Joining a table to itself on a shifted number.
- Grouping rows and counting them.
- Removing repeated results with DISTINCT.

## Pattern

Go through the values once, keeping just enough about the values seen so far to extend the best run.

## Key insight

For runs of a given length, the smallest value that ends one is the most useful to keep. A smaller end leaves more room for later values, so one value per run length is enough.

## Questions that lead there

1. How many ways are there to keep or drop each value in a list of 2,500? Could you check them all?
2. Take two equal values. Can both sit in one rising run?
3. For each position, what is the longest rising run that ends exactly there?
4. Which earlier values could extend that run, and what do you already know about their runs?
5. Are the smallest ends for each length in order? What does that let you do when a new value arrives?

## Traps

- **Taking each value that beats the last one kept.** Ask: "Would keeping a smaller value earlier leave more room?" Let them run `greedy-trap`.
- **Only comparing neighbours.** Ask: "Must the kept values be next to each other?" Let them run `neighbours-trap`.
- **Letting equal values count as rising.** Ask what a run of nine 4s should give. Let them run `all-equal`.

## Prerequisites

- Arrays and nested loops.
- Binary search on a sorted array.
- Saying why keeping the smallest end is safe.

## Pattern

Simulation: follow the rules one step at a time, and keep only the state the next step needs.

## Key insight

The next demand needs only the number of gifts in the bag now. Carry that one number along, and no earlier demand is ever looked at again.

## Questions that lead there

1. Show `question`. The first demand is 4. How many gifts are in the bag after it, and does it refill?
2. What about the demand of 5? What are its output and the gifts the next demand finds?
3. Could you give the output for a demand if you saw only that demand? What else do you need?
4. Now take five demands. With nothing remembered, how would you find what the bag holds before the fifth? Show `replay`, then step through it.
5. Which cells in each row are new work? What were the orange ones replayed for?
6. What is the one thing to remember so that no row starts over? Show `one-number`, and step to the first demand.
7. Before the second step: the demand is 5 and the bag holds 4. What is the output, and what does the next demand find?
8. At the third step, exactly 3 gifts are left. Does the bag refill? Which words in the statement decide it? Show `early-refill` for what happens otherwise.
9. At the fourth step, which number goes in the output: what was left, or the full bag?

## Traps

- **Refilling at the threshold.** Using `<=` in place of `<`. Ask what "fewer than" says about an exact match. Let them run `exact-threshold-trap`.
- **Subtracting before checking.** The invalid demand's gifts are gone for the next one. Ask what the next demand should find. Let them run `example-2`.
- **Storing -1 as the count.** The output is -1, but the bag still holds its gifts. `example-2` catches this too.
- **Giving the count from before the refill.** The output comes after the refill. Let them run `example-1`.

## Prerequisites

- A loop over a list, and adding to a list of results.
- The difference between "fewer than" and "at most".

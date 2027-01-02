## Pattern

Two steps, one after the other. Reach the target with next permutation, `k` times. Then fill the places from the left and count neighbour swaps.

## Key insight

Each needed digit comes from its nearest copy, and it costs one swap for every digit it passes. All of those digits must end up after it, so no order of swaps does better.

## Questions that lead there

1. Show `question`. What are the two separate jobs hidden in this task?
2. How would you find the target with no cleverness at all? Show `list-and-count`, then step through it.
3. Once you have the target, how could you be sure of the fewest swaps? Show `swap-rounds`, then step through it.
4. How many arrangements would 1,000 digits have? Which parts of the list did we use?
5. You have one arrangement. To get the next larger one, should the change be near the left or near the right?
6. Which digit can go up, and to what? What should the digits after it look like? Show `step-up`, then step through it.
7. Now look at `num` and the target. Which place would you fix first, and where does its digit come from?
8. How many swaps does that digit cost, and can any of them be avoided? Show `bring-forward`, then step through it.
9. The digit you need appears twice. Does it matter which one you bring? Show `far-copy`, then step through it.

## Traps

- **Bringing a far copy.** Ask what a swap of two equal digits changes. Let them run `repeated-digits`, which gives 2 where the answer is 1.
- **One step too few.** Stepping one time fewer than asked lands one arrangement early. Let them run `two-digit-swap`, which then gives 0 where the answer is 1.
- **Leaving the tail as it is.** After the swap the tail is still in its largest order. Let them run `one-odd-digit`, which gives 9 where the answer is 1.
- **Treating equal as larger.** When the search from the right stops at two equal digits, no digit after it is larger. Let them run `example-3`, where the code fails.
- **Exchanging two far digits directly.** That moves the digits between them nowhere, so later places are counted wrongly. Let them run `example-1`, which gives 2 where the answer is 3.

## Prerequisites

- Arrays, and swapping two items in place.
- Comparing two digit strings of the same length from the left.

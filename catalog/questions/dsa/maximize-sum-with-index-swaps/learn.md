## Pattern

Dynamic programming along the indices, with one best score for each way to leave the last index: kept or swapped.

## Key insight

The next link reads only the lower value at the last index. So among all the sets of swaps that end with the same choice, only the best score can matter.

## Questions that lead there

1. Show `question`. Which terms does index 1 take part in?
2. Swap one index. Does the difference inside it change? Which terms can change?
3. How would you find the best score with no cleverness at all? Show `every-choice`, then step through it.
4. How many sets of swaps are there for 20 indices? For 5,000?
5. Stay on the last step. What do the four sets in one row have in common?
6. Suppose a fourth index came next. Which single value would its link read? Could a lower score in that row ever overtake the row's best?
7. So how many numbers must we carry from one index to the next?
8. Show `two-totals`, then step through it. In the bottom grid, where does each sum start, and why is one crossed out?
9. At index 1 the larger box is 22. Does the best answer come through it? What does that say about keeping only the leader?
10. What do the two boxes hold at index 0, and why are they equal?

## Traps

- **Taking the larger link at each index and never looking back.** Ask: "What does this choice leave for the next index?" Let them run `greedy-link-trap`.
- **Forgetting the links.** With gaps alone, swaps would never matter. Let them run `example-1`, where the gaps give only 8.
- **Linking to the wrong lower value.** After a swap, the value below comes from the first array. Let them run `three-way` if their code always reads the second.
- **Using a 32-bit total.** Ask how large 5,000 gaps of almost a million can get. Let them run `extremes-max` in a language with fixed sizes.

## Prerequisites

- Arrays and absolute differences.
- Keeping a running best while scanning once.

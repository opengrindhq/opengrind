## Pattern

Count what is left behind, not what is taken. The cards you never take form one block in the middle, so search that block instead of every split of the ends.

## Key insight

Taking `a` cards from the left and `k - a` from the right leaves a single block of `n - k` cards in the middle. Maximizing the score means minimizing the points in that block. The total never changes, so the answer is the total minus the cheapest block of the right length.

## Questions that lead there

1. How many ways are there to split `k` cards between the two ends? What does each split cost to add up?
2. For one split, which cards are not taken? Are they next to each other?
3. Does the leftover block always have the same length, whatever the split?
4. If the leftover block has a fixed length, how can you get the sum of the next block from the sum of the one before it?
5. What do you do with the total of all the cards?

## Traps

- **Taking the bigger end first.** Ask what the card next to the bigger end is worth. Let them run `greedy-trap`.
- **Searching for the best run of k cards.** The cards you take are not one run. Let them run `run-trap`.

## Prerequisites

- Prefix sums and running totals.
- Reasoning about which cards remain after a choice.

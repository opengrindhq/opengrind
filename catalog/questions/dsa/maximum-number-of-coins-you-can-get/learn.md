## Pattern

Greedy distribution with sorting, pairing extreme elements from opposite ends of a sorted array.

## Key insight

Every round requires someone to take a pile larger than yours, and someone to take a pile smaller than yours. To maximize your sum, sacrifice the absolute smallest remaining pile to the third participant, while pairing your pile with the absolute largest remaining pile for the first participant.

## Questions that lead there

1. Can you ever take the single largest pile in any round?
2. Since the first participant must take the largest pile in the round, what is the best pile you can hope to get?
3. How many piles does the third participant receive across all rounds?
4. Which piles in the array should you give away to the third participant to avoid wasting high values?
5. After giving the smallest `n` piles away, how should the top `2n` piles be paired?

## Traps

- **Consecutive sorted triplets.** Assuming triplets must consist of adjacent numbers in sorted order. Caught by `consecutive-trap`.
- **Taking the largest pile.** Claiming the highest element of each pair instead of the second highest. Caught by `take-largest-trap`.
- **Single-triplet edge case.** Mishandling the minimal input size of 3 piles. Caught by `min-three`.

## Prerequisites

- Sorting arrays and indexing patterns.
- Greedy exchange arguments.

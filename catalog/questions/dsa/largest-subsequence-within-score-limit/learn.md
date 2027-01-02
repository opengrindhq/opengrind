## Pattern

Binary search on the answer: try a length, add up its lowest costs, and rule out every length on one side of it.

## Key insight

Once the length is fixed, every position has one fixed cost, so the lowest score is the sum of the lowest costs. Drop one position from a choice and the rest get cheaper too. So the lowest score rises with the length, and one total settles a whole side.

## Questions that lead there

1. Show `question`. What does position 1 cost if you choose one position? And if you choose two?
2. Why is it hard to pick positions one at a time?
3. Suppose you must choose exactly two. What does each position cost, and which two would you take? Show `one-length`, one stage at a time.
4. With no cleverness at all, how would you find the largest length that fits? Show `every-length`, then step through it.
5. Position 4 is chosen at length 3. Is it chosen at length 2? What does that say about reusing a choice?
6. How much work is this for 100,000 positions?
7. Take the cheapest choice of three and drop one. What happens to the two that are left? Show `drop-one`, one stage at a time.
8. You try one length and it fits. Which lengths are settled? What if it is over the limit?
9. Where should the low end start, if maybe no length fits?
10. Which length should you try first? Show `halve-lengths`, then step through it.
11. When mid fits, why does lo move onto mid and not past it?
12. What does the search return when even one position costs too much?

## Traps

- **Taking the smallest values.** Ask what a small value far along the list costs. Let them run `raw-value-trap`.
- **Adding one position to the last choice.** Ask whether the cheapest single position is always in the cheapest pair. Let them run `example-4`.
- **Ordering the positions once, by their cost at length 1.** Ask whether that order holds at a longer length. Let them run `sawtooth`.
- **Taking the first k positions.** Ask whether a large value near the start can be worth skipping. Let them run `unsorted-small`.
- **Counting positions from 0.** Ask what the first position costs at length 1. Let them run `single-too-big`.
- **Starting the low end at 1.** Ask what the search returns when nothing fits. Let them run `example-3`.
- **Rounding the middle down.** Ask what the middle is when the two ends are next to each other, and whether the range then shrinks. Let them run `single-fits`.
- **Requiring a score below the limit.** Ask whether a score equal to the limit is allowed. Let them run `exact-fit`.
- **Adding up the costs in 32 bits.** Ask what the last of 100,000 positions costs at length 50,000. Let them run `full-row`.

## Prerequisites

- Binary search over a sorted range.
- Sorting a list and adding up its first few items.
- Why a sum can need 64 bits.

## Pattern

Prefix sums on a sorted list, with a binary search for each target: split the list at the target, and turn each side into a count and a sum.

## Key insight

Once the numbers are sorted, the ones at most the target come first and the ones above it come last. The first group needs its count times the target, minus its sum. The other group needs its sum, minus its count times the target. The kept sums never change from one target to the next.

## Questions that lead there

1. Show `question`. What does the answer for the first target add up?
2. How would you get every answer with no cleverness? Show `every-distance`, then step through it.
3. How many distances is that for 100,000 numbers and 100,000 targets?
4. Look at the picture at target 5. Which rows need blue squares, and which have orange ones? What order would put each colour together?
5. Take only the rows that stop short. If you know how many there are and what they add up to, how many blue squares are there?
6. Now the rows that run past. What do you take away from their sum?
7. Which sums could we need for some target? Show `kept-sums`, then step through it.
8. How do we find how many numbers are at most the target without checking them all? Show `find-split`. Before each step, ask which boxes the middle one settles.
9. Show `two-blocks`, then step through it. Before each step, ask for the blue count and the orange count.
10. What if a number equals the target? Does it matter which group it joins?

## Traps

- **Counting only the numbers below the target.** Ask what happens to a number that is too large. Let them run `one-below-one-above`.
- **Letting the two sides cancel.** One absolute value around the whole sum hides steps. Ask what 1 and 5 each need for target 3. Let them run `one-below-one-above`.
- **Leaving the list in its given order.** Ask what the first few boxes tell you about the rest. Let them run `shuffled`.
- **Taking a position for a count.** The last number at most the target sits one place before the count. Ask how many numbers there are when all of them are small. Let them run `above-all`.
- **Changing the numbers for good.** Each target starts from the original list. Let them run `many-queries`.
- **Adding in 32 bits.** Ask how large the sum of the whole list can get. Let them run `max-same-values`.

## Prerequisites

- Sorting a list, and what it costs.
- Halving a sorted list to find a place in it.
- Absolute difference as the distance between two numbers.

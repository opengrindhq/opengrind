## Pattern

A sliding window of fixed size, over the elements that stay and not the ones removed.

## Key insight

However you split the `k` removals between the two ends, what stays is one block of `n - k` elements side by side. So find the block with the largest sum. Moving it one place changes its sum by one addition and one subtraction.

## Questions that lead there

1. Show `question`. Does the order of the removals change what is left?
2. So what is the one thing you choose? How many choices are there?
3. How would you find the best one with no cleverness at all? Show `every-split`, then step through it.
4. How much adding up is that for 10,000 elements when `k` is 5,000?
5. Look at the blue elements in every row. What do you notice about where they sit, and how many there are?
6. Compare two neighbouring rows. Which blue elements did you add up twice?
7. The block moves one place right. Which elements change, and what happens to the sum? Show `slide`, then step through it.
8. After the first move the sum went down. Why keep going?
9. Now try the first idea most people have: always remove the smaller end. Show `smaller-end`, then step through it. Which element did it never see?
10. What does the block look like when `k` is 0? And when `k` is the length of the array?

## Traps

- **Removing the smaller end first.** Ask what sits behind the larger end. Let them run `small-random`.
- **Stopping one split early.** Ask which split takes everything from the front. Let them run `all-from-start-trap`.
- **Making the block k elements long.** The block holds what stays, so it is n minus k long. Let them run `increasing`, where the two lengths differ.
- **Stopping when the sum drops.** A later block can still win. Let them run `example-4`.
- **A 32-bit sum.** In C++ or Java, ask how large the sum can get. Let them run `all-max-large`.

## Prerequisites

- Arrays and running totals.
- Updating a sum when one item enters and one leaves.

## Pattern

Removing from the two ends is the same as keeping one block in the middle. Turn the problem around and look for the block to keep.

## Key insight

Every value is positive. The block that stays must sum to the total minus x. Among blocks with that sum, the longest one means the fewest removals. Positive values make the window safe: once a window is over the target, extending it only makes it worse, so shrinking from the left is always right.

## Questions that lead there

1. If you remove values only from the ends, what is left in the middle?
2. What must the middle sum to?
3. Which block of that sum is the longest? Why does a longer block mean fewer operations?
4. Can you find the longest block in one pass? When do you move the left end?
5. What happens when every value must go? Is there a block that is empty?

## Traps

- **Taking the smaller end first.** Ask what the big value at the far end could do. Let them run `small-ends-trap`.
- **Shrinking the window only once.** Ask whether one drop is always enough. Let them run `big-last-value`.
- **Forgetting the empty block.** Ask what the answer is when x is the whole sum. Let them run `all-removed`.

## Prerequisites

- Prefix sums, or a running total.
- Two indices that move in one direction across an array.
- Why positive values make a running sum monotone.

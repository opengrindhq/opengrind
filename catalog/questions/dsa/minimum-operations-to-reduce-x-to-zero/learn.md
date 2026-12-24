## Pattern

A sliding window over the part you keep: takes from the two ends turned into one block in the middle.

## Key insight

The takes sum to x exactly when the block left in the middle sums to the total minus x. Fewest takes means the longest such block. Every value is positive, so a window finds it in one pass.

## Questions that lead there

1. Show `question`. Does the order you take the values in change what they sum to?
2. So which two numbers describe any set of takes? How would you try them all? Show `every-split`, then step through it.
3. Look at two rows next to each other. Which values does the second one add up again?
4. Whatever you take from the ends, what shape is the part that is left?
5. The whole array sums to 29 and the takes must sum to 19. What must the part that is left sum to?
6. Two blocks have that sum. Which one do you want, and why?
7. A block has gone over that sum. Can a later end ever fix it? So what do you do with its first value?
8. Show `window`, then step through it. When the 9 arrives, how many values have to leave?
9. The window is under the target. Could a later start with the same end be a match?
10. There is a loop inside a loop. How many times can one value come in, and how many times can it leave?

## Traps

- **Taking the smaller end first.** Ask what the big value at the far end could do. Let them run `small-ends-trap`.
- **Dropping only one value.** Show the drop-one picture and ask which block was never reached. Let them run `big-last-value`.
- **Forgetting the empty block.** Show the take-all picture and ask what is left when x is the whole sum. Let them run `all-removed`.

## Prerequisites

- Arrays and positions counted from zero.
- Keeping a running sum.
- Why adding a positive value always makes a sum larger.

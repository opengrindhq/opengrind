## Pattern

Interval dynamic programming. Work out every block of neighbouring potions, shortest first. Build each longer block from two shorter ones and a last merge.

## Key insight

Every order ends with one last merge, which joins a left block and a right block. A block always ends as the same color, the sum of its colors wrapped at 100, whatever order was used inside. So each side is a smaller question of its own, and the block's answer is the best place for the last merge.

## Questions that lead there

1. Show `question`. If you merge the first two potions, what color do you get, and how much smoke?
2. For the whole row, we don't know which merge comes first. What do we know about the last one?
3. How would you find the best place for the last merge with no cleverness at all? Show `every-split`, then step through it.
4. At the last step, which blocks were asked for more than once?
5. How many different blocks can a row of `n` potions have?
6. Show `same-color` with only the left two merged first. What color will the other order end with? Now step to the end.
7. What changes with the order inside a block, and what doesn't? What does that let us do with each side?
8. If you knew the least smoke of every shorter block, how would you work out a longer one?
9. Which blocks can you work out first? Show `blocks`, then step through it. Before each step, ask which two cells will be read.
10. How can you get the color of any block without adding it up again?
11. Would making the cheapest merge each time work? Show `cheapest-now`, then step through it. Which potions did the big colors need?

## Traps

- **Forgetting to wrap a block's color.** Ask: "What color do two potions of 99 become?" Let them run `no-mod-trap`.
- **Making the cheapest merge first.** Ask: "After that merge, what does the big color get multiplied by?" Let them run `cheapest-first-trap`.
- **Counting only the last merge.** The smoke that built the two sides counts too. Let them run `example-1`: without it, the answer comes out as 16.
- **Filling the table row by row from the top.** Ask what the top right cell reads. The cells below it must be there first, so go from short blocks to long. Let them run `example-1`.
- **Wrapping the running totals.** A later total can then be smaller than an earlier one, and in C++, Java and JavaScript the remainder of a negative number is negative. Keep the totals plain, or add 100 before taking the remainder. Let them run `example-4`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Recursion that tries every choice.
- Running totals, and the sum of a stretch as one subtraction.
- The remainder operator, `%`.

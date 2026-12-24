## Pattern

Fix the middle of three choices, and look up the best partner on each side from answers prepared in one pass.

## Key insight

A window left of the middle can never overlap one right of it. So once the middle is fixed, each side just takes its largest sum, and that can be written down for every position beforehand.

## Questions that lead there

1. Show `question`. How many windows of length 2 are there, and how would you name each one?
2. How would you find the best three with no cleverness at all? Show `every-choice`, then step through it.
3. How many choices is that for 20,000 numbers and windows of length 1?
4. Look at the grid for one middle start. What stays the same in all its cells?
5. If the middle is fixed, does the choice on the left change what is allowed on the right? So how many cells of the grid need adding up? Show `fixed-middle`, then step through it.
6. How can you get any window's sum without adding its numbers again? Show `window-sums`, then step through it.
7. Walking from the left, what must you remember to know the best window so far? What do you write when two tie? Show `from-the-left`, then step through it.
8. Now walk from the right end. Which of two tied windows is the earlier one this time? Show `from-the-right`, then step through it.
9. For a middle at `b`, which box do you read in each row, so nothing overlaps? Show `two-looks`, then step through it.

## Traps

- **Taking the biggest window first.** Ask: "What does the biggest window block?" Let them run `greedy-middle-trap`.
- **Moving on a tie from the left.** Ask which start the dictionary rule wants when two windows tie. Let them run `rightmost-tie-trap`.
- **Staying put on a tie from the right.** Ask which window is earlier when you walk backward. Let them run `right-tie-trap`.
- **Reading the box next to the middle.** The left window must end before the middle one starts, so the box is a whole window away. Let them run `big-block-middle`.
- **Replacing the kept choice on an equal total.** A later middle can't give an earlier answer. Let them run `best-at-ends`.

## Prerequisites

- Arrays and a single pass that keeps the best value so far.
- Prefix sums, or the running totals behind them.

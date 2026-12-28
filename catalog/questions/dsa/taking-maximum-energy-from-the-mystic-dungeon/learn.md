## Pattern

Suffix sums with a stride: totals to the end of the line, built from the far end, moving `k` places at a time.

## Key insight

After its first stop, the walk from magician i is exactly the walk from magician i + k. So each total is one energy plus a total that is already known.

## Questions that lead there

1. Show `question`. Once you pick a start, is there anything left to choose?
2. How would you find the best start with no cleverness at all? Show `every-walk`, then step through it.
3. Which rows add a number nobody added before? What are the other rows doing?
4. Compare the walk from magician 0 with the walk from magician 2. What is the only difference?
5. If someone told you the total from magician 2, how would you get the total from magician 0?
6. Which box must be ready before box i? So which end should you fill from?
7. Which boxes need no other box at all? How many of those are there?
8. Show `fill`, then step through it. Before each step, ask which box the arrow will come from and what the sum will be.
9. When every box is filled, where can the answer be?
10. What if every walk loses energy? Show `zero-floor`, then step through it.

## Traps

- **Starting the best at zero.** Ask what the smallest possible answer is. Let them run `all-negative`.
- **Trying only the first k starts.** A longer walk isn't always better, because it may pick up a loss first. Let them run `example-2`.
- **Stopping while ahead.** The walk must go on to the end of the line, even through losses. Let them run `example-1`.
- **Filling from the front.** The box ahead isn't finished yet, so it holds one energy and not a total. Let them run `one-lane`.

## Prerequisites

- Loops that move several places at a time, and loops that run backwards.
- Running totals over a list.

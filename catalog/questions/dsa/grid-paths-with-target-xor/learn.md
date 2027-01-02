## Pattern

Dynamic programming over a grid, where each cell keeps one count for each XOR value.

## Key insight

Two paths that reach a cell with the same XOR get the same numbers after it, so they both count at the end or neither does. Numbers below 16 can only make 16 values, so a cell needs 16 counts, however many paths reach it.

## Questions that lead there

1. Show `question`. What decides whether a path counts, and when do you know it?
2. How would you count them with no cleverness at all? Show `every-path`, then step through it.
3. This grid has 6 paths. Guess how many a 20 by 20 grid has.
4. Look at the values in the list. How many different ones are there? If every number is below 16, how many can there ever be?
5. Show `same-value` up to where the two paths meet. They passed different numbers. What is the same about them?
6. Both now go on to the same last cell. Can one of them count and the other not? Show the rest of the picture.
7. So what is the least a cell must remember about the paths that reach it?
8. What is 5 XOR 3, and then XOR 3 again? So if a path's value is `x` after a cell with the number 3, what was it before?
9. From which cells can a path arrive? Show `fill`, then step through it, and ask for the green column before each step.
10. Which count in the last cell is the answer? Which rows of counts could we have thrown away by then?

## Traps

- **Starting the first cell at value 0.** Ask: "Is the first cell's number part of the XOR?" Let them run `example-1`.
- **Adding the neighbours' counts without XORing in this cell's number.** Ask: "A path arrives with value 1 and this cell holds 3. What is its value now?" Let them run `example-1`.
- **Keeping only yes or no for each value.** Ask: "How many paths have this value here?" Let them run `example-2`.
- **Keeping only the paths whose value already equals the target.** Ask: "Can a path with another value now still end on the target?" Let them run `example-4`.
- **Leaving out the modulo.** Ask how many paths a big grid of zeros has. Let them run `zeros-40`.

## Prerequisites

- XOR of two numbers, and that XORing the same number twice undoes it.
- Counting the paths through a plain grid, from above and from the left.
- Taking a large count modulo `10^9 + 7` as you go.

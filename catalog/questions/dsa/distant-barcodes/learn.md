## Pattern

Spreading out equal items: sort them by how often they appear, then fill every other position.

## Key insight

Take two neighbours in the new row. In the list, the stretch from one to the other covers at least half the items, counting both. With the most common barcode first, no block can be both that long and split between the two fills. So no barcode meets its own copy.

## Questions that lead there

1. Show `question`. Which barcode is the hardest to keep apart from its own copies?
2. If equal barcodes sit together in a list, how could you place that list so that copies land two positions apart?
3. Does it matter which barcode comes first? Show `by-value`, then step through it. Which barcode got split, and why did it touch itself?
4. In a row of seven, how many copies of one barcode fit with no two touching? What about a row of eight?
5. Which block should go first, then? Show `most-first`, then step through it. Why is no 2 left for a gap?
6. What if the first block is too short to fill every even position? Show `carry-over`, then step through it. Which block is split?
7. Look at the bracket. How many items does it cover, and how long is the longest block? What does that say about the neighbour?

## Traps

- **Sorting by value.** Ask which block gets split between the even and the odd positions. Let them run `trap-values`.
- **Keeping the input order.** Ask what keeps equal barcodes two positions apart in the first place. Let them run `short-trap`.
- **Filling the odd positions first.** Ask how many odd positions a row of five has. Let them run `example-1`.
- **Rounding half down.** Ask how many even positions a row of five has. Let them run `example-1`.

## Prerequisites

- Counting with a map.
- Sorting with a custom key.
- Filling a list two positions at a time.

## Pattern

Sort on one side so that only the other side is left to compare. Then find the longest strictly rising run of heights, by keeping the smallest outer height for each nest size and placing each new height with a binary search.

## Key insight

With the narrowest first, and the tallest first when widths are equal, two envelopes nest exactly when the later one is taller. So the largest nest is the longest rising run of heights. Of two nests of one size, the one with the shorter outside fits in more envelopes later, so only that height is worth keeping.

## Questions that lead there

1. Show `question`. Which envelopes fit in the shaded one? Why does the dot on its edge not count?
2. The list comes in any order. If you sort it by width, which envelopes could sit inside a given one?
3. Every nest has an outermost envelope. If you knew the largest nest for every earlier envelope, how would you work out this one's?
4. Show `ending-here`, then step through it. Before each step, ask which dots are strictly inside the box, and what the new best will be.
5. How many pairs is that for 100,000 envelopes?
6. The widths are in order now. Can you forget them and look only for heights that rise? Show `same-width`, then step through it. Which two envelopes should not both count?
7. How could the sort itself stop two equal widths from ever rising?
8. Two nests have the same size, with outer heights 5 and 4. Which one would you rather keep, and why?
9. Keep one height for each nest size. Do those heights rise? How would you find the place of a new height?
10. Show `smallest-tails`, then step through it. Before each step, ask whether the height replaces a tail or adds a size, and which tail.
11. After 6 × 4 is placed, are the tails one real nest? What does their number tell you?

## Traps

- **Equal widths, shortest first.** Ask whether two envelopes of one width can both be in a nest. Show same-width and step through it. Let them run `same-width-trap`.
- **Letting equal heights follow each other.** Ask where an equal height should go: in the same place, or after it. Let them run `equal-box-trap`.
- **Reading the tails as the nest.** Ask which envelope each tail came from, and whether those fit together. Let them run `example-4`.
- **Expecting the nest to start with the narrowest envelope.** Ask whether the first envelope in the order has to be used. Let them run `best-in-middle`.

## Prerequisites

- Sorting by one value, then by another when the first is equal.
- Binary search for the first item not smaller than a value, in a sorted list.
- The longest rising run in a list, looking at every earlier value.

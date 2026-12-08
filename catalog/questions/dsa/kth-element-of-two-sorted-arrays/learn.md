## Pattern

Find a cut in two sorted lists that splits the first k elements of their merge, and check each guessed cut with one comparison.

## Key insight

The first `k` elements of the merged array come from a cut: some number from one list, the rest from the other. A cut is right when the last element on each side is no bigger than the first element on the other side. That test gets harder as the cut moves, so the cut can be searched like a sorted list.

## Questions that lead there

1. How many steps does a plain merge take to reach the kth element?
2. If you take `i` elements from the shorter list, how many come from the longer one?
3. For a given cut, which two values must you compare to know it is right?
4. As the cut moves, does that comparison flip once or many times?
5. What range of cuts is possible at all?

## Traps

- **Throwing away the wrong half.** Ask: "The middles are different. Which side's front half can you safely drop?" Let them run `swapped-halving-trap`.
- **Forgetting an array can be empty for a cut.** Let them run `short-against-long`.
- **Taking the wrong one of the two last values.** Let them run `all-of-a-first`, where the answer is on one side only.

## Prerequisites

- Merging two sorted lists.
- Searching a range of counts by halving it.

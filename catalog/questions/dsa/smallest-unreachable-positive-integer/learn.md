## Pattern

One pass over a sorted list, keeping a single running number.

## Key insight

If every value from 1 up to r can be made, an element at most r plus 1 keeps that true and raises r by the element's size. An element bigger than r plus 1 leaves r plus 1 out. Every later element is at least as big, so none of them can fill that gap, and the scan can stop.

## Questions that lead there

1. Which values can you make from just the first element?
2. If you add the next element, which values can you make now? Is there a value you skipped?
3. What is the largest value you can make so far? Call it r.
4. When the next element is bigger than r plus 1, what is r plus 1? Can a later element make it?
5. When the next element is at most r plus 1, how far does the reachable range extend?
6. So what can you keep as the only state, and when can you stop?

## Traps

- **Counting elements instead of summing them.** Ask: how far can you count with the list 1, 2, 3, 20? Let them run `index-trap`.
- **Assuming the total plus one.** Ask: does every value up to the total really get made? Let them run `gap-trap`.
- **Looking for the smallest number missing from the list.** Ask: can a missing value still be made from smaller elements? Let them run `smallest-missing-trap`.
- **Duplicates that raise the reach.** Ask: how does a repeated small element change what you can make? Let them run `dup-gap`.

## Prerequisites

- Arrays and a single pass over them.
- Sorting, and why the order of the elements matters for a scan.
- Saying why a greedy step is safe, at least informally.

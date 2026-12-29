## Pattern

Two pointers that both move forward: one ends the front that stays, the other starts the back that stays, and the block between them is cut out.

## Key insight

When the front takes a value, the back must start after that value's last copy. The front never gives a value back, so the start of the back only moves forward.

## Questions that lead there

1. Show `question`. After one block is cut out, what pieces are left?
2. Where could two equal values still be hiding: inside one piece, or across the two?
3. How would you find the smallest cut with no cleverness at all? Show `every-cut`, then step through it.
4. How many cuts is that for 100,000 values, and what does checking one cost?
5. Look at the finished grid. In each row that has a cut that works, where does the first one sit, compared with the row above?
6. What if we take the longest clean front and the longest clean back, each on its own? Show `ends-alone`, then step through it. What are the red values?
7. Start with an empty front. How early can the back start? Show the start of `grow-front`.
8. The front takes the 5. Which 5 in the list matters now, and where must the back start?
9. The front takes the 2. Does the back have to move? What happens to the size of the cut?
10. Could the back ever move left again? Step through `grow-front`.
11. When does the front have to stop growing?

## Traps

- **Checking each end only against itself.** Ask whether a value in the front can still show up in the back. Let them run `cross-clash`.
- **Keeping only the back.** Ask whether some front values can stay too. Let them run `example-4`.
- **Growing the front past its first repeat.** Ask what happens when the front takes a value it already has. Let them run `example-2`.
- **Looking only at the newest value's last copy.** The front takes the 2. Ask what the 5 already in front still demands. Let them run `example-4`.
- **Counting one value too many.** The front holds positions before p and the back starts at j. Ask how many positions lie from p up to j, without j. Let them run `example-4`.

## Prerequisites

- A set, to know whether a value has been seen.
- A hash map from a value to a position.
- Scanning a list from either end.

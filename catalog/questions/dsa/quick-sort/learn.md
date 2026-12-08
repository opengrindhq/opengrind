## Pattern

Split by a pivot: one pass puts one value in its final place, then the two sides are sorted the same way.

## Key insight

After a pass, everything left of the pivot is smaller and everything right of it is not smaller. The two sides never need to be compared with each other, so each one is a smaller sort of its own.

## Questions that lead there

1. After one pass with the rightmost value as the pivot, where does that value sit? What do you know about the values on each side?
2. How small does a piece have to get before it needs no work?
3. What happens on input that is already in order? How many passes does it take, and how big is each one?
4. Which side should you recurse into, and which can you loop over instead? What does that do to the call depth?
5. What must a pass do with values equal to the pivot?

## Traps

- **Dropping values equal to the pivot.** Ask: "The pivot is 5 and there is another 5. Where does the second one go?" Let them run `duplicates-mixed`.
- **Recursing into only one side.** Ask: "After the first pass, which values are still unsorted?" Let them run `negatives`.

## Prerequisites

- Arrays and swapping two values by index.
- Recursion, and why a deep call stack can fail.

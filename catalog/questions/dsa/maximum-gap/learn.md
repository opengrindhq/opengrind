## Pattern

Sort the values into slices of equal width. The biggest step must sit between slices, so only each slice's ends are needed.

## Key insight

With n values there are n - 1 steps covering the range, so the biggest step is at least the width of a slice. A step inside a slice is always smaller, so the answer is a step between two slices that have values in them.

## Questions that lead there

1. Once the list is sorted, what does the answer look like?
2. If the values were spread evenly, how big would each step be? Could the biggest step be bigger than that?
3. How wide can a slice be, if you want no step to hide inside one?
4. What do you need to keep about a slice, to know the steps across it?
5. What happens to a step that crosses a slice with no values in it?
6. What must you check before dividing by the slice width?

## Traps

- **Comparing neighbouring slices only.** Ask: "What happens to the step that crosses an empty slice?" Let them run `empty-bucket-gap`.
- **Rounding the slice width down.** Ask: "How wide is a slice when the range is shorter than the number of steps?" Let them run `dense-range`.
- **Assuming the values are spread evenly.** Ask: "If the values are uneven, is the average step still the biggest?" Let them run `uneven-spread`.

## Prerequisites

- Sorting, and why sorting gives neighbours.
- Integer division and rounding up.
- Keeping a running minimum and maximum.

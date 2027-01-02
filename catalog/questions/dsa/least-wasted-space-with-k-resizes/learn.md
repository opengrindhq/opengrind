## Pattern

Dynamic programming over splits: cut a list into a limited number of stretches, and decide where the last one starts.

## Key insight

Once the resize times are known, each stretch takes its largest need as its size. The last stretch wastes the same however the earlier times were split, so those times only need their own least waste with one resize fewer.

## Questions that lead there

1. Show `question`. With no resize at all, what size do you need, and how much is wasted?
2. Say the resize times are already fixed. What size would you give the times between two of them, and why not bigger?
3. So what is left to choose? Show `splits`, then step through it.
4. How do you work out what one stretch wastes from its size, its length and its needs?
5. How many splits are there when resizes are plentiful?
6. Look only at the last stretch. Does its waste depend on how the times before it were split?
7. If the last stretch starts at time 3, what do you need to know about times 0 to 2, and with how many resizes?
8. Where could you keep that answer so it is worked out once? Show `fill`, then step through the row with no resize.
9. Now step through the row with one resize. Why does each arrow start in the row above?
10. Why does the code never force you to use every resize?

## Traps

- **Resizing at the biggest rises.** Ask: "Could it pay to resize when the need falls?" Let them run `rise-trap`.
- **Sizing a stretch by its first need.** A later need may be larger, and then the array is too small. Let them run `one-size-no-resize`.
- **Counting k stretches instead of k + 1.** The starting size is free. Let them run `zigzag-pair`.
- **Writing over the row above while reading it.** One pass then uses more resizes than it is allowed. Let them run `zero-resizes`.

## Prerequisites

- Running sums, to get the sum of any stretch in one subtraction.
- Filling a table where each cell reads cells that are already final.

## Pattern

Range updates counted by where they start: add up the positive differences between neighbours (a difference array).

## Key insight

An operation that reaches a column from the left also covers the column before it. So at most `previous` operations can carry on, and every square above that height needs an operation that starts right here. A drop only stops operations, which is free.

## Questions that lead there

1. Show `question`. What does one operation look like on these columns of squares?
2. Show `strips` up to height 2. How many operations has it taken so far?
3. Look at height 3. Columns 1 and 4 both need a square there. Can one operation add both? Then step through the rest of `strips`.
4. How many squares could this method look at, with 100,000 columns and values up to 100,000?
5. Every strip has one left end. What could we count instead of strips?
6. Column 0 is 1 tall and column 1 is 3 tall. How many operations can come into column 1 from the left? How many must start there?
7. Column 2 is lower than column 1. Does it need anything new? What happens to the extra operation?
8. What will column 4 cost? Show `climbs`, then step through it.
9. Could a cleverer plan use fewer operations? Can one operation start at two columns?

## Traps

- **Counting climbs, not heights.** One operation per climb looks right until a climb is tall. Ask: "The 8 comes after a 3. How many operations must start at the 8?" Let them run `tall-jump`.
- **Adding the drops.** Every difference goes into the total, the negative ones too. Ask: "Does stopping an operation give one back?" Let them run `drop-then-rise`.
- **Forgetting the first climb.** The walk starts from the first value instead of 0. Ask: "How tall is the first column before any operation?" Let them run `one-unit`.
- **Answering with the largest value.** It works only when the target never climbs again after a drop. Let them run `example-2`, where the largest is 6 and the answer is 7.

## Prerequisites

- Scanning an array once while keeping the value before.
- What a contiguous range is.
- Saying why a count can't be any smaller, at least informally.

Keep a line of whole numbers. The line starts with the values in `nums`, in the order given. New values join at the back, and no value ever leaves.

A number is unique when it appears exactly once in the line. The first unique number is the unique number nearest the front.

Implement the class `FirstUnique`:

- `FirstUnique(nums)` starts the line with `nums`, in order.
- `showFirstUnique()` returns the first unique number, or `-1` if no number is unique.
- `add(value)` adds `value` to the back of the line.

The picture shows the third example: the line at the start, then the calls.

<figure data-figure="question"></figure>

`nums` may hold repeats, and `value` may already be in the line.

## Constraints

- `nums` holds between 1 and 100000 values.
- Each value in `nums`, and each `value` given to `add`, is from 1 to 100000000.
- There are at most 50000 calls to `showFirstUnique` and `add` in total.

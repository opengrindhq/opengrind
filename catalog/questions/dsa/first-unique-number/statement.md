Keep a line of whole numbers. The line starts with the values in `nums`, in the order given. New values can join at the back.

A number is unique in the line when it appears exactly once. The first unique number is the unique number that stands earliest in the line.

Implement the class `FirstUnique`:

- `FirstUnique(nums)` starts the line with `nums`, in order.
- `showFirstUnique()` returns the first unique number in the line, or `-1` if no number in the line is unique.
- `add(value)` adds `value` to the back of the line.

## Constraints

- `nums` holds between 1 and 100000 values.
- Each value in `nums`, and each `value` given to `add`, is from 1 to 100000000.
- In total, there are at most 50000 calls to `showFirstUnique` and `add` together.

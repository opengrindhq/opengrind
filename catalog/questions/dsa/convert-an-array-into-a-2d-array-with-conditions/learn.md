## Pattern

Count how often each value occurs, then place each occurrence by its order among the copies of that value.

## Key insight

A row can hold one copy of a value, so the value that repeats most sets the number of rows. Placing the k-th copy of each value into row k meets that minimum and keeps every row free of repeats.

## Questions that lead there

1. If a value appears three times, what is the fewest rows it can fit in?
2. Can two copies of the same value share a row?
3. Which value sets the number of rows for the whole list?
4. For one value, which row should its second copy go into?
5. How do you know which copy of a value you are placing as you walk the list?
6. Does a row ever need to be opened before the copy that uses it arrives?

## Traps

- **Opening a row only when the current one is full of repeats.** Ask: "Could the next value fit in an older row?" Let them run `trap-consecutive-runs`.
- **Keeping one copy of each value.** Ask: "Does every element have to be used?" Let them run `trap-keep-one-copy`.

## Prerequisites

- Lists of lists and building rows as you go.
- Counting occurrences with a map.

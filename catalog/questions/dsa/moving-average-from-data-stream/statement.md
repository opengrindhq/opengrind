Build a class that follows a stream of integers and reports their moving average.

`MovingAverage(size)` sets the group size. `next(val)` adds `val` to the stream and returns the average of the last `size` values, counting `val`. If fewer than `size` values have arrived so far, average all of them.

## Constraints

- `1 <= size <= 10^4`
- `-10^5 <= val <= 10^5`
- `next` is called at most `10^4` times.

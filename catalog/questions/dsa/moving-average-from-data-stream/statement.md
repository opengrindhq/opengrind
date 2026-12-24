Build a class that follows a stream of integers, which arrive one at a time, and reports their moving average.

Implement the class `MovingAverage`:

- `MovingAverage(size)` sets how many of the latest values to average.
- `next(val)` adds `val` to the stream and returns the average of the last `size` values, counting `val`. If fewer than `size` values have arrived so far, it averages all of them.

The average is a decimal number and is not rounded. An answer within `0.00001` of the exact one is accepted.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= size <= 10^4`
- `-10^5 <= val <= 10^5`
- `next` is called at most `10^4` times.

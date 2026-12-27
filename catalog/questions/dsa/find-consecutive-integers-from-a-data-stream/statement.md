Integers arrive one at a time. After each one, say whether the last `k` integers are all equal to a target `value`.

Implement the `DataStream` class:

- `DataStream(int value, int k)` sets the target and the length, and starts with an empty stream.
- `boolean consec(int num)` adds `num` to the end of the stream. It returns `true` if the last `k` integers, `num` included, are all equal to `value`. Otherwise it returns `false`. If fewer than `k` integers have arrived, it returns `false`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= value, num <= 10^9`
- `1 <= k <= 10^5`
- At most `10^5` calls to `consec` are made.

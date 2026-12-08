Integers arrive one at a time in a stream. Build a class that is set up with a target `value` and a length `k`. Each time a new integer arrives, the class reports whether the last `k` integers in the stream are all equal to `value`.

The class has two parts:

- The constructor takes `value` and `k` and starts with an empty stream.
- `consec(num)` adds `num` to the stream. It returns `true` if the last `k` integers are all equal to `value`, and `false` otherwise. If fewer than `k` integers have arrived, the answer is `false`.

## Constraints

- `1 <= value, num <= 10^9`
- `1 <= k <= 10^5`
- At most `10^5` calls to `consec` are made.

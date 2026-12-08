A bank keeps a log of how many guards work each day. `security[i]` is the guard count on day `i`, counting days from 0. You are also given a number `time`.

Day `i` suits a robbery when all three of these hold:

- at least `time` days come before it, and at least `time` days come after it,
- the guard counts on the `time` days leading up to it never rise, so `security[i - time] >= ... >= security[i]`, and
- the guard counts on the `time` days following it never fall, so `security[i] <= ... <= security[i + time]`.

Return every such day. Any order is accepted.

## Constraints

- `1 <= security.length <= 10^5`
- `0 <= security[i] <= 10^5`
- `0 <= time <= 10^5`

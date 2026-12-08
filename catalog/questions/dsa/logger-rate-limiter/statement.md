A logging service receives messages with timestamps in whole seconds. Each distinct message may be printed at most once in any 10-second span. A message printed at second `t` is held back until second `t + 10` arrives. Other messages are not affected.

Calls arrive in non-decreasing timestamp order. Several calls can share the same timestamp.

Implement the `Logger` class:

- `should_print_message(timestamp, message)` answers `true` when the message may print at that second, and `false` when it must be held back. A printed message counts as printed at that timestamp.

## Constraints

- `0 <= timestamp <= 10^9`
- Timestamps never decrease from one call to the next.
- `1 <= message.length <= 30`
- At most 10^4 calls to `should_print_message`.

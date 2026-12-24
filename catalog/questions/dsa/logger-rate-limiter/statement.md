Many programs send messages to one log. The same message can arrive again and again, so the logger prints it only once in a while. Every message comes with the second it arrives.

Implement the class `Logger`:

- `Logger()` starts with nothing printed.
- `should_print_message(timestamp, message)` returns `true` if the message prints at second `timestamp`, and `false` if it is held back.

A message is held back when the same message printed less than 10 seconds ago. So after printing at second `t`, it can print again from second `t + 10`. A call that is held back prints nothing, so it doesn't restart the wait. Different messages don't affect each other.

Timestamps never decrease from one call to the next, and several calls can share a second. Two messages are the same only if every character matches, spaces and capitals included.

The picture shows the calls of the fourth example, one row for each message.

<figure data-figure="question"></figure>

## Constraints

- `0 <= timestamp <= 10^9`
- `1 <= message.length <= 30`
- There are at most 10^4 calls to `should_print_message`.

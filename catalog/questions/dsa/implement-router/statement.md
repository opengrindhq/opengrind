Build a router that holds data packets. Each packet has a `source`, a `destination` and a `timestamp`. Two packets are duplicates when all three values match.

Implement a `Router` class with these methods.

- `Router(memory_limit)` makes an empty router that can hold at most `memory_limit` packets at a time.
- `add_packet(source, destination, timestamp)` stores a packet and returns `true`. If the same packet is already stored, it changes nothing and returns `false`. If the router is full, it first drops the oldest stored packet, the one that arrived first.
- `forward_packet()` removes the oldest stored packet and returns it as `[source, destination, timestamp]`. If no packet is stored, it returns an empty list.
- `get_count(destination, start_time, end_time)` returns how many stored packets have that destination and a timestamp from `start_time` to `end_time`, both included.

A packet that was dropped or forwarded is no longer stored, so the same packet can be added again.

The timestamps passed to `add_packet` never go down from one call to the next, but they can repeat.

The picture below shows the calls of the first example, with what each one is given.

<figure data-figure="question"></figure>

## Constraints

- `2 <= memory_limit <= 10^5`
- `1 <= source, destination <= 2 * 10^5`
- `1 <= timestamp <= 10^9`
- `1 <= start_time <= end_time <= 10^9`
- At most `10^5` calls in total are made to `add_packet`, `forward_packet` and `get_count`.

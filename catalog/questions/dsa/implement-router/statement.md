Build a router that holds data packets in memory. Each packet has a `source`, a `destination` and a `timestamp`. Two packets are duplicates when all three values match.

Implement a `Router` class with these methods.

- `Router(memory_limit)` creates a router that can hold at most `memory_limit` packets at a time.
- `add_packet(source, destination, timestamp)` stores a packet and returns `true`. If a packet with the same three values is already stored, store nothing, drop nothing and return `false`. If storing the new packet would go over the memory limit, first drop the oldest stored packet, the one that arrived first and has not left yet.
- `forward_packet()` removes the oldest stored packet and returns it as `[source, destination, timestamp]`. If no packet is stored, return an empty list.
- `get_count(destination, start_time, end_time)` returns how many stored packets have that destination and a timestamp from `start_time` to `end_time`, both included.

The timestamps passed to `add_packet` never go down from one call to the next.

## Constraints

- `2 <= memory_limit <= 10^5`
- `1 <= source, destination <= 2 * 10^5`
- `1 <= timestamp <= 10^9`
- `1 <= start_time <= end_time <= 10^9`
- At most `10^5` calls in total are made to `add_packet`, `forward_packet` and `get_count`.

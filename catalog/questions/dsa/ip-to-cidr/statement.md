You are given an IPv4 address as a string, `start`, written as four decimal parts from 0 to 255 separated by dots. You are also given a count, `n`.

The range is the `n` consecutive addresses that begin at `start`.

Return the smallest list of CIDR blocks that covers exactly that range. Each block is written `a.b.c.d/x`: a dotted address, then a slash and a prefix length `x`. A block with prefix length `x` covers 2 to the power of (32 - `x`) addresses, starting at `a.b.c.d`. Its first address must be a multiple of its size. A block must not cover any address outside the range.

List the blocks in order, from the lowest address upward.

## Constraints

- `start` is a valid IPv4 address: four decimal parts, each from 0 to 255.
- `1 <= n <= 2^32`
- Treat `start` as a 32-bit number. The range stays inside the IPv4 space: `start` plus `n` minus 1 is at most `2^32 - 1`.

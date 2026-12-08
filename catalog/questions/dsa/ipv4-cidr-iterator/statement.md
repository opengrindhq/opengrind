Build an iterator over the IPv4 addresses in a CIDR block.

The class is created with a block written as `a.b.c.d/p`. The block holds every address that shares the first `p` bits with `a.b.c.d`, and the remaining bits take every value. Bits of `a.b.c.d` after the first `p` are ignored.

`has_next()` returns true while at least one address is left. `next()` returns the next address in ascending order as a dotted-decimal string: four decimal octets separated by dots, with no leading zeros.

## Constraints

- `block` looks like `a.b.c.d/p`, where each octet is an integer from 0 to 255 and `0 <= p <= 32`.
- Across one test, at most `10^5` calls in total, counting the constructor.
- `next` is only called when `has_next` is true.

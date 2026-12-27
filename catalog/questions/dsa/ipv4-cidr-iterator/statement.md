Build an iterator over the IPv4 addresses in a CIDR block.

An IPv4 address is 32 bits, written as four octets such as `192.168.1.0`. An octet is 8 bits, written as a number from 0 to 255.

The class is created with a block written as `a.b.c.d/p`. The block holds every address whose first `p` bits are the same as those of `a.b.c.d`. The other bits take every value, whatever they are in `a.b.c.d`.

<figure data-figure="question"></figure>

- `next()` returns the next address of the block, from lowest to highest. Write it as four octets separated by dots, with no leading zeros.
- `has_next()` returns true while at least one address is left.

## Constraints

- `block` looks like `a.b.c.d/p`, where each octet is an integer from 0 to 255 and `0 <= p <= 32`.
- Across one test, at most `10^5` calls in total, counting the constructor.
- `next` is only called while an address is left.

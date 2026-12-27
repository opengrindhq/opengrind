You are given an IPv4 address, `start`, as a string, and a count, `n`. An address is four parts from 0 to 255 separated by dots. It stands for one 32-bit number, so the next address after `10.0.0.255` is `10.0.1.0`.

Cover the `n` consecutive addresses that begin at `start` with **CIDR blocks**. A block is written `a.b.c.d/x`, where `x` is from 0 to 32:

- It holds 2 to the power of `32 - x` addresses in a row, beginning at `a.b.c.d`. So `/32` holds 1 address, `/31` holds 2 and `/30` holds 4.
- Its first address, as a number, must be a multiple of how many addresses it holds.

<figure data-figure="question"></figure>

Return the shortest list of blocks that covers exactly these `n` addresses and no others. List the blocks from the lowest address to the highest.

## Constraints

- `start` is a valid IPv4 address.
- `1 <= n <= 2^32`
- The last address of the range is at most `255.255.255.255`.

## Reverse the binary string

The hard part is the width. `n` has 32 binary digits, and the zeros at the top count too.

The plainest code writes the digits out as text. `bits` is `n` in binary, padded with zeros to 32 digits, highest bit first. `flipped` is that text read backwards. `result` is the number `flipped` makes in base 2.

Take the first example, `n = 13`, drawn with the question. `bits` is 28 zeros and then `1101`. `flipped` is `1011` and then 28 zeros, which is 2952790016.

The padding is the trap. Without it, 13 is just `1101`, and backwards that is `1011`, or 11. The test `one-bit` catches it: 1 must become 2147483648, a single 1 at the very top.

The texts always hold 32 characters, so this takes O(1) time and O(1) space. But it builds two texts only to move bits.

## Move one bit at a time

Reading backwards means taking the lowest bit of `n` first. Code can do that without text.

`low = n & 1` is the lowest bit left in `n`. Shifting `result` left by one makes room at its end, and `| low` puts the bit there. Then `n >>= 1` drops that bit, so the next one is lowest. The first bit read is pushed up by every later pass, so it ends highest.

When should the loop stop? It is tempting to stop when `n` is 0. The picture below runs that mistake on 13. Its passes are the same as the correct loop's first four. Watch where the bits are when it stops.

<figure data-figure="stops-early"></figure>

The four bits are in the right order, but in the wrong place. The correct loop always makes 32 passes. The other 28 each bring in one of the leading zeros of `n`, and push the four bits up to the top.

### Why each bit lands in its place

Count passes and places from 0. Bit p of `n` is read in pass p. The 31 - p passes after it each move it up one place, so it ends at bit 31 - p. That is its mirror place: bit 0 goes to the top, and bit 31 to the bottom.

The top bit must be read like any other. Code that clears it first, as if `n` were signed, returns 0 for `top-bit-only`, which is 2147483648. The answer there is 1.

There are always 32 passes of a few operations, so this is O(1) time. It keeps a few numbers: O(1) space.

## Swap neighbours, then bigger blocks

The loop moves one bit a pass. One line of code can move all 32 at once, if each swap moves every bit by the same distance, the width of its block.

If two blocks are each backwards inside, swapping them makes the double block backwards. A single bit is already backwards. So swap single bits, then pairs, then blocks of 4, 8 and 16, and the whole number is reversed. The picture below follows the first three swaps inside one byte, which is 8 bits, and the last two on the four bytes.

<figure data-figure="swap-groups"></figure>

Each swap uses a mask, a number whose 1s pick the bits to keep. `0x55555555` has a 1 in every even place. `(n & 0x55555555) << 1` moves the even bits up one place. `(n >> 1) & 0x55555555` moves the odd bits down one. OR joins the two, and all neighbours have swapped. The other four lines do the same with wider masks and shifts of 2, 4, 8 and 16.

For 13, the five lines give 14, 11, 176, 45056 and then 2952790016. Leave out the last swap and the answer stops at 45056, with every 1 in the wrong half.

In JavaScript, use `>>>` and end with `>>> 0`. Its other bit operators give signed 32-bit values, so a 1 in bit 31 would read as a negative number.

This is five swaps where the loop made 32 passes. Both are O(1) time and O(1) space, but the swaps do far less work on each call.

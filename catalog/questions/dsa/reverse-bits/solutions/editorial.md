## Reverse the binary string

The hard part is the width: `n` must be read as all 32 of its bits, the zeros at the top included.

The plainest code writes the bits out as text. `bits` is `n` in binary, padded with zeros to 32 digits, highest bit first. `flipped` is that text read backwards, and `result` is the number `flipped` makes in base 2.

Take the first example, `n = 13`, drawn with the question. Its low bits are `1101`, so `bits` is 28 zeros and then `1101`. `flipped` is `1011` and then 28 zeros, which reads as 2952790016.

The padding is the trap. Without it, 13 is just `1101`, and backwards that is `1011`, or 11. The test `one-bit` catches it: 1 must become 2147483648, a single 1 at the very top.

The texts always hold 32 characters, so this takes O(1) time and O(1) space. But it turns a number into text and back only to move its bits.

## Move one bit at a time

Reading the text backwards means taking the lowest bit of `n` first. Code can do that without text.

Start `result` at 0 and repeat 32 times. `low = n & 1` is the lowest bit of what is left of `n`. Shifting `result` left by one makes room at its bottom, and `| low` puts the bit there. Then `n >>= 1` drops that bit, so the next one is lowest.

Why does each bit land in its mirror place? Bit p of `n` is read in pass p, counting from 0. The 31 - p passes after it each shift `result` left once more. So it ends at bit 31 - p: bit 0 at the top, bit 31 at the bottom.

For 13, the first four passes read 1, 0, 1 and 1, and `result` becomes 1, 2, 5 and then 11, which is `1011`. Now `n` is 0, and the other 28 passes each shift in a 0: the leading zeros of `n`.

So the loop must run 32 times, not until `n` is 0. Stopping early leaves out those 28 shifts, and 13 gives 11. The test `one-bit` catches that too. The top bit of `n` must be read like any other. Code that clears it first, as if `n` were signed, returns 0 for `top-bit-only`, which is 2147483648, instead of 1.

There are always 32 passes of a few operations, so this is O(1) time. It keeps only `result`, `low` and `n`: O(1) space.

## Swap in halves, then smaller groups

The loop moves one bit a pass. To move many at once, look at where each bit must go.

Number the places 0 to 31. Each place number fits in 5 bits, and its mirror, 31 - p, is p with all 5 of those bits flipped. Flipping the lowest of them swaps every place with its neighbour. Flipping the next swaps every pair with the pair beside it. The others swap nibbles, bytes and the two 16-bit halves. Do all five swaps, in any order, and every bit reaches its mirror place.

Each swap is a line of code. `0x55555555` has a 1 in every even place. `(n & 0x55555555) << 1` moves the even bits up one place, and `(n >> 1) & 0x55555555` moves the odd bits down one. OR joins the two, and every pair of neighbours has swapped. The masks `0x33333333`, `0x0F0F0F0F`, `0x00FF00FF` and `0x0000FFFF`, with shifts of 2, 4, 8 and 16, do the other four.

Follow 13 through. Swapping neighbours turns `1101` into `1110`, which is 14. Swapping pairs gives `1011`, which is 11. Swapping nibbles moves it up 4 places, to 176. Swapping bytes moves it up 8 more, to 45056, and swapping halves up 16 more, to 2952790016.

Leave out a stage and some bits never reach their place: without the halves, 13 gives 45056. In JavaScript, use `>>>` and end with `>>> 0`. Its bit operators work on signed 32-bit values, so a 1 in bit 31 would read as a negative number.

Five swaps of a few operations each, where the loop made 32 passes: O(1) time and O(1) space.

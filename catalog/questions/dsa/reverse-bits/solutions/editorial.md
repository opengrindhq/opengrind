## Reverse the binary string

Write `n` as 32 binary digits, padded with leading zeros. Reverse the digits and read them back as a number. Writing and reading take a fixed 32 steps, so the time is O(1) and the extra space is the 32-character string. This is the easiest version to get right, but it does more work than needed when the function is called many times.

## Move one bit at a time

Start the answer at 0. Repeat 32 times: take the lowest bit of `n`, shift the answer left and add that bit, then shift `n` right. Each bit lands at its mirror position. The loop runs 32 times, so the time is O(1) and the space is O(1). The loop must run the full 32 steps. Stopping at the highest set bit leaves out the zeros at the top.

## Swap in halves, then smaller groups

Think of the 32 bits as one block. Reversing a block is the same as reversing each half and then swapping the two halves. Apply that idea at every size: swap adjacent bits, then pairs, nibbles, bytes, and finally the two 16-bit halves. Each stage uses one mask and two shifts. There are five stages, each doing constant work, so the time is O(1) and the space is O(1).

Walk through `n = 13`, which is `1101` in the low bits, with bits 0, 2 and 3 set. The first stage swaps neighbours: bit 0 moves to 1, bit 2 moves to 3, and bit 3 moves to 2. The low four bits now read `1110`, which is 14. The later stages carry those bits up to positions 31, 29 and 28, so the answer is 2952790016.

## Pattern

Splitting a number with masks: keep one kind of bit, shift it, then join the parts with OR.

## Key insight

All bits at even positions move one place right, and all bits at odd positions move one place left. So two masks and two shifts swap every pair at once.

## Questions that lead there

1. Show `question`. Which bit does the one at position 4 swap with? What should the six digits be after every swap?
2. In `n = 1` there is only one digit. What is its partner, and what is the result?
3. How would you swap a single pair? How many pairs can `n` have, if it is at most 10^9?
4. Look at the bits at even positions only. How far does each one move, and which way? And the others?
5. So what could move all the bits at even positions in one operation? What would go wrong if you shifted all of `n`?
6. Show `all-pairs`. Which number would you AND with `n` to keep only the blue bits? Then step through it.
7. Before the last step: in one column, can `down` and `up` both hold a bit of `n`? So is OR safe?
8. The mask in the picture has six digits. How long must the real one be, and how do you write it in hexadecimal?
9. Show `masks-too-short`, then step through it. At which operation is the bit lost?

## Traps

- **Masks that end at position 16.** The 16-bit masks 0xAAAA and 0x5555 pass every example. Let them run `high-bit-trap`, where 65536 must become 131072.
- **Shifting the wrong way.** Ask where the bit at position 2 must go. Let them run `two`, where 2 must become 1.
- **Shifting without the masks.** `(n >> 1) | (n << 1)` sends every bit both ways. Let them run `two`, which then gives 5.
- **Stopping at the highest 1.** A loop over only the digits that n has leaves a top bit at an odd position without its partner, the 0 above. Let them run `four`, where 4 must become 8.

## Prerequisites

- Binary numbers, and what each position is worth.
- AND and OR on bits, and shifting left and right.
- Hexadecimal digits, each of which stands for four bits.

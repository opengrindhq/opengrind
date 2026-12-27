## Pattern

Cover a range with power-of-two blocks: at each step take the biggest one that may start here and still fits.

## Key insight

The next block must start at the first address not covered. The lowest 1 of that address, in binary, limits its size, and so does the count left. The biggest size within both limits is always right.

## Questions that lead there

1. Show `question`. What would the list look like with one block for every address, and what is wrong with it?
2. Ten addresses are left. What is the biggest block size that fits in ten?
3. Show `count-only`, then step through it. What does a dot mean, and why is the first block not a real one?
4. Which address must the next block start at? Could it start earlier or later?
5. Show `walk` at its start. Go down the column of 5: how big a block may start there?
6. Step through `walk`. At each step, which limit decided the size: the start or the count?
7. At 8, a block of 8 may start. Why don't we take it, and why is 4 still allowed there?
8. Could a list with a smaller block at `cur` be shorter? What fills the rest of the bigger block's space?
9. How could you find the bottom dot without trying each size? Show `lowest-one`, then step through it.
10. What does that give for address 0.0.0.0, and what should the limit be there?

## Traps

- **Sizing by the count alone.** Ask whether a block of 4 may start at 10.0.0.5. Let them run `unaligned-start`.
- **Sizing by the start alone.** Ask how many addresses are left when the biggest allowed block is taken. Let them run `two-singles`.
- **Forgetting that zero has no 1.** Ask what the size becomes when the address is 0.0.0.0. Let them run `single-address`.
- **A 32-bit count.** Ask what 2^32 turns into in 32 bits. Let them run `whole-space`.

## Prerequisites

- Binary numbers, and powers of two.
- Bitwise AND and shifts.
- An IPv4 address as one 32-bit number.

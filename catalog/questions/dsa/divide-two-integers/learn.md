## Pattern

Count how many copies of one number fit into another, cutting off doubled chunks from the largest down. This is long division in base two.

## Key insight

Adding a number to itself doubles it, so a few additions make chunks of 1, 2, 4, 8 copies. Going down from the largest, what is left is always less than twice the next chunk. So each chunk is tried once and used at most once, and 32-bit inputs need at most 32 chunks.

## Questions that lead there

1. Show `question`. What does a quotient count?
2. What can you do with the signs so they stay out of the way?
3. What is the simplest loop that counts the copies? Show `one-copy`, then step through it.
4. How many steps would that take for 2,147,483,647 over 1?
5. Could one step remove more than one copy? How do you get two copies of the divisor without multiplying?
6. When should the doubling stop? Show `double-up`, then step through it.
7. Which chunk would you cut first? Show `cut-chunks`, then step through it.
8. At the chunk 4, only 3 units are left. What do you do, and what happens to the count?
9. After a chunk has been tried, can it fit again? Why not?
10. What must you do to the count before you return it?

## Traps

- **Floor rounding for negative quotients.** Ask what your language's division, or a right shift, gives for -7 and 2. Let them run `mixed-sign-floor-trap`.
- **The one overflow.** Ask which pair of inputs gives a quotient just above the 32-bit range. Let them run `overflow-min-by-minus-one`.
- **Repeated subtraction at full size.** Ask how many steps the simple loop takes on `max-by-one`. Let them estimate it before they run it.
- **The absolute value of -2^31.** In C++ and Java, ask whether it fits in 32 bits. Let them run `min-by-one`.

## Prerequisites

- What a quotient and a remainder are, and what rounding toward zero means.
- Powers of two, and that adding a number to itself doubles it.

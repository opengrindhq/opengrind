## Pattern

Repeated squaring, also called binary exponentiation: halve the number of factors by working out one product for every equal pair, and keep only remainders.

## Key insight

All the copies of X are equal, so one multiplication, base times base, gives every pair at once and leaves half as many. When the count is odd, one has no partner and goes into the result. Dropping whole Ms after each multiplication never changes the final remainder.

## Questions that lead there

1. Show `question`. What would you do with these copies, and what do you return?
2. How would you do it with no cleverness at all? How many digits could the full power have?
3. Say a product is 243 and M is 100. If you multiply by 3 again, what happens to the two whole 100s? Do you need to keep them?
4. Show `one-at-a-time`, then step through it. What is the grey part, and why can it go?
5. How many multiplications is that when N is a billion?
6. The copies are all the same. If you work out one pair, which other pairs do you know?
7. Eleven copies can't all pair up. What do you do with the one that has no partner? Show `brick-rows` and take the first step.
8. What does each new brick stand for? Predict the next row before you step: how many bricks, and what is each worth?
9. The third row has two bricks. Does one go into the result? Why not?
10. At the end, look down any column. How many green bricks does it have, and what does that prove?
11. How many copies does each green brick hold? How is that written in the number 11?
12. What if you forget to take the remainder of the base? Show `base-overflows`, then step through it.

## Traps

- **Never reducing the base.** It doubles in length each round and overflows 64 bits. Let them run `overflow-trap`.
- **Multiplying remainders in 32 bits, or as JavaScript numbers.** Two remainders below a billion multiply to almost a billion billion. Let them run `power-of-two`.
- **Squaring the base before using it.** Ask what one copy of X should give. Let them run `single-power`.
- **Losing the brick with no partner.** Halving an odd count rounds down. Ask where the extra one went, then let them run `odd-exponent`.
- **Multiplying one copy at a time.** The answer is right, but too slow. Let them run `large-max`.

## Prerequisites

- What a remainder is, and the mod operator.
- Odd and even numbers, and halving that rounds down.
- How large a 32-bit and a 64-bit integer can get.

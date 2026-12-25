## Multiply position by position

There are far too many good strings to list. But we only need to count them, and the rules look at one position at a time.

An even position can hold 5 digits: 0, 2, 4, 6 or 8. An odd position can hold 4: 2, 3, 5 or 7. The digit you pick at one position never limits another. So each new position multiplies the count by its number of choices.

The picture below does this for `n = 3`. Watch the grid: each string of one digit grows into four strings of two digits.

<figure data-figure="every-string"></figure>

The product soon gets huge, so the code keeps only its remainder modulo 1000000007 after each step. That is safe: taking the remainder early never changes the final remainder of a product.

This is one multiplication for each position, so O(n) time and O(1) space. With `n` at 10¹⁵ and a billion steps a second, it would run for more than eleven days.

## Fast powers of each part

The loop multiplies by the same two numbers over and over. The order of a product doesn't matter, so gather the equal factors first. The picture below does this for `n = 13`.

<figure data-figure="two-groups"></figure>

So the answer is 5 to the power `even_positions`, times 4 to the power `odd_positions`. Only the two counts matter, and each comes from one division.

Each power is still a long row of equal copies. But equal copies make equal pairs. Work out `base × base` once, and it stands for every pair, so half as many copies are left. If one copy has no partner, multiply it into `result` first.

The picture below works out both powers for `n = 13`, then multiplies them.

<figure data-figure="pair-off"></figure>

Seven copies took three rounds. The largest `n` has 5 × 10¹⁴ copies in each group, and those take only 49. This is called fast exponentiation, or repeated squaring.

In the code, `left` is the number of copies left and `base` is the value of each. Halving `left` rounds down, which drops the copy that already went into `result`.

### Why it is right

A round swaps pairs for their squares and may move one copy into `result`. Neither changes the full product. When no copies are left, `result` holds all of it.

### The traps

**Swapping the groups.** Index 0 is even, so the 5s get the extra position when `n` is odd. Giving it to the 4s returns 32000 on the test `seven-positions`, and the answer is 40000.

**Losing digits.** Each remainder is below 1000000007, but two of them multiplied can pass 10¹⁸. That needs a 64-bit integer in C++ and Java. A JavaScript number is exact only up to about 9 × 10¹⁵, so that code uses BigInt. The test `sixty-positions` catches both mistakes, and also powers worked out as floating-point numbers.

### Cost

Each round halves the copies left and does at most two multiplications. That is O(log n) time. Only a few numbers are kept, so it is O(1) space.

## Push the minus signs together, then try the last one everywhere

We would like every number to be positive. But a move always flips two cells, so fixing one number can spoil its neighbour.

Look at what one move does to the minus signs. Flip a negative cell with a positive neighbour, and the minus sign moves one cell over. Flip two negative cells, and both minus signs are gone.

So minus signs can walk through the grid, and two that meet cancel. The picture below pushes them along one winding path that visits every cell. Watch for the step where two orange cells meet.

<figure data-figure="push"></figure>

Three minus signs went in, and one came out. We can't remove it, but we can put it on any cell. The next picture walks it back over the whole grid and notes the total each time.

<figure data-figure="try-everywhere"></figure>

The best total is 46, with the minus sign on the 2. This is correct, because every cell gets its turn. Each step makes at most one move, so the time is O(n²). The copy of the grid, the path and the totals take O(n²) space. It does far more work than we need, though.

## Total the sizes, and keep one cell negative only when the count is odd

In the end only two facts mattered: whether a minus sign was left over, and which cell had the smallest size. The size of a number is its value without the sign, also called its absolute value. We can find both facts in one pass, without a single flip.

Take a grid with no zeros first. A move changes the number of negative cells by 2, or not at all. So an odd count stays odd, and an even count stays even. This is the **parity** of the count, and something that no move changes is called an **invariant**.

- **Even count:** the minus signs cancel in pairs. The answer is the total of all sizes.
- **Odd count:** one minus sign is left. A cell of size `s` that is subtracted, not added, lowers the total by `2 × s`. So we leave it on the smallest size.

The picture below reads the same grid once. It keeps the total of the sizes, the count of negatives and the smallest size.

<figure data-figure="count"></figure>

### Zeros

A zero has no sign, so a minus sign pushed onto it disappears. The count can then change by 1. The code needs no special case: with a zero in the grid, the smallest size is 0, and taking off `2 × 0` changes nothing.

### The traps

The smallest size may belong to a positive cell. On `[[-5, 2], [3, 4]]` the minus sign should move from the 5 to the 2, which gives 14 - 4 = 10. Looking only at negative cells gives 14 - 10 = 4.

Turning every number positive without counting is wrong too. On `[[-1, 2], [3, 4]]` it returns 10, but one minus sign must stay, so the answer is 8.

### Cost

Each of the n² cells is read once, so the time is O(n²). Three numbers are kept, so the space is O(1). The total can reach 250 × 250 × 100,000 = 6.25 billion, so it needs a 64-bit integer.

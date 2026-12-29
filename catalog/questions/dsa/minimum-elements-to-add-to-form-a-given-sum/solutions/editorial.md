## Append the largest value that helps

We can append any values within the limit, so there are endless ways to reach the goal. The question is which one uses the fewest.

Start with what the array gives us. Its order doesn't matter, and neither does any single number in it. Only the sum does. So the task is to move one number, the sum, to the goal.

One new value moves the sum by at most `limit`. While more than that is missing, append a full-size value towards the goal. When what is missing fits within the limit, append exactly that, and stop.

The picture below does this for `[3, -2, 1]`, with a limit of 3 and a goal of 9. Watch the last arrow: it is shorter than the others, but it still costs one value.

<figure data-figure="walk"></figure>

This is correct, because a full-size value always leaves the least to do. Taking the best step each time like this is called a greedy algorithm. When the goal is below the sum, the walk is the same with negative values.

But it takes one pass of the loop for each value. With a limit of 1 and a goal of a billion, that is about a billion passes. The time is O(n + |goal − sum| / limit), and the space is O(1).

## Divide the gap by the bound, rounding up

Look at the values the walk appended: 3, 3 and 1. All are full size except perhaps the last. So we don't need to walk. We only need to count how many pieces of size `limit` cover the distance.

Call that distance the gap: `|goal − sum|`. The picture below lays it out as boxes, with `limit` boxes to a row. Each row is one new value.

<figure data-figure="rows"></figure>

Whole-number division, `gap // limit`, counts only the full rows. Here it gives 2, and the walk needed 3. The last row is partly used, and it needs a value too.

So we round up. Adding `limit - 1` before dividing does it with whole numbers only: `(gap + limit - 1) // limit`.

What if there is no partly used row? The next picture checks that, with a gap of 8 and a limit of 2.

<figure data-figure="no-remainder"></figure>

The spares are always one box short of a row. So they can finish a row that has been started, but never fill one alone. A gap of 0 gives 0 for the same reason.

### Why no answer is smaller

With `k` new values, the sum moves by at most `k × limit`. So the rows must hold every box of the gap, and the count is the fewest rows that can. The walk shows that this many is enough.

### The traps

**Losing the last piece.** With `nums = [2]`, a limit of 3 and a goal of 0, the gap is 2. Plain division gives 0, but one value, -2, is needed.

**Always adding one.** `gap // limit + 1` fixes that case and breaks others. With `nums = [2, 2]`, a limit of 2 and a goal of 10, the gap is 6. That is exactly 3 values, and this version says 4.

**A sum too big for 32 bits.** A hundred thousand values of a million add up to 100 billion. In C++ and Java, keep the sum and the gap in a 64-bit integer.

### Cost

Adding up the array looks at each number once, so the time is O(n). The rest is one subtraction, one addition and one division, however far away the goal is. Only a few numbers are kept, so the space is O(1).

## Try every earlier position

Every value is worth points, so skipping one feels like a waste. But one small value can cost two fees, one to reach it and one to leave it.

The picture below lands on everything, with `nums = [6, 3, 9, 2, 5, 4]` and `x = 5`. Watch what the 2 costs.

<figure data-figure="take-all"></figure>

So the walk has to choose what to skip. Jumping only when the next value pays for its own fee doesn't work either. From the 6, going to the 3 loses 5 and adds 3. It looks bad, but then the 9 and the 5 are free. The rule skips the 3, pays the same fee to reach the 9, and ends with 15. The best is 18.

A walk can't be judged one jump at a time. Instead, ask a smaller question: what is the best score of a walk that ends exactly here?

Its last jump came from some earlier position. The walk up to that position should be the best one ending there, because a better start only adds to the total. So try every earlier position. Take its best score, subtract `x` if the jump changes between even and odd, and keep the most. Then add the value here.

The picture below fills one score at a time. The bottom row shows what each earlier position brings.

<figure data-figure="every-way-in"></figure>

Building each answer from smaller answers already worked out is called dynamic programming.

### Why it is correct

Every walk that ends at a position came from one of the earlier ones, and we weigh them all. The walk may stop anywhere, so the answer is the largest score in the row. Taking the last one is a mistake: with `nums = [5, 1, 9, 2]` and `x = 100`, the last score is -83, but the answer is 15.

### Cost

Position `j` looks back at `j` others. For 100,000 values that is about 5 billion looks, so it is O(n²) time. The row of scores takes O(n) space. It is too slow.

## Keep the best score for each parity

Look at the ways in again. A number's **parity** is whether it is even or odd, and it alone decides the fee. All the earlier even positions cost the same to come from. So do all the odd ones.

If two positions cost the same, the one with the higher score always wins. So only two earlier scores matter: the best that ends on an even value, and the best that ends on an odd one.

The picture below puts the same scores in two lanes, one for each parity. At each step only the blue box and the orange box are read. Red boxes are beaten, and never matter again.

<figure data-figure="lanes"></figure>

For each new value:

- **Stay:** take the best score of its own parity, for free.
- **Cross:** take the best score of the other parity, minus `x`.

Add the value to the larger of the two. That score then updates the best of its own parity, and the answer if it is higher. The two parities work as two states, and the walk moves between them. This is often called a state machine.

### Why it is correct

These are the same scores as before. We only stopped looking at positions that another one beats at the same price.

Before any walk reaches a parity, its best must be minus infinity, not 0. Zero would let a walk start there for free, without the first value. With `nums = [3, 4]` and `x = 100`, that mistake returns 4, but the answer is 3.

Scores can reach 100 billion, which is too big for a 32-bit integer. Use a 64-bit one.

### Cost

Each value takes two looks and a few sums, so this is O(n) time. Two best scores and the answer are all we keep, so it is O(1) space.

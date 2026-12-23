## Halve the range of values and count

Finding a repeat is easy if you can remember what you have seen. Here you can't: a set of seen numbers grows with the list, and sorting changes it. Comparing every pair needs no memory, but it takes O(n²) time.

But there are n + 1 numbers and only n values, one number too many. That extra can be tracked down by counting.

Pick a middle value, `mid`, and count the numbers that are `mid` or less. Only `mid` different values fit there. If the count is bigger than `mid`, two of those numbers must be equal, so the repeat is `mid` or less. This is the pigeonhole principle.

If the count is not bigger, the extra number is on the other side. The numbers above `mid` outnumber the values above `mid`, so the repeat is up there.

So one count rules out a whole side. In the picture below, on the fourth example, compare the blue cells in the two rows.

<figure data-figure="halve-values"></figure>

This is binary search on the answer: the list isn't sorted, but the values 1 to n are. Extra copies or missing values change nothing, because we only count numbers against values.

### Cost

Each step reads all n + 1 numbers, and each step halves the values left. For 100,000 values that is 17 steps. So it takes O(n log n) time. It keeps a few integers: O(1) space.

## Walk the jumps and find where the loop starts

Can we avoid reading the list again and again? Every number is between 1 and n, so every number is also a position in the list.

So read the list as arrows: position `i` points to position `nums[i]`. Equal numbers point to the same position. The repeated value is the one position with two or more arrows into it. The picture below draws the fourth example this way.

<figure data-figure="jumps"></figure>

Now start at position 0 and follow the arrows. The walk never ends, and there are only n + 1 positions, so it must go round a loop. No arrow leads to 0, so 0 is outside the loop. The position where the way in joins the loop has one arrow from outside and one from inside. **That position is the repeated value.**

### Get onto the loop

Remembering the positions you pass would use too much memory, so use two walkers. `slow` follows one arrow a step and `fast` follows two. Once both are on the loop, `fast` gains one position on `slow` at each step, so it can't jump over it. In the picture below, watch `fast` come round behind `slow`.

<figure data-figure="meet"></figure>

They meet on 5, and the answer is 6. The meeting is only somewhere on the loop. Returning it is the usual mistake, and the hidden test `meeting-trap` catches it: on `[2, 1, 4, 3, 2]` the walkers meet on 4, but 2 repeats.

### Find where the loop starts

The meeting does tell us one thing. `fast` made twice as many jumps as `slow` and ended on the same position. So its extra jumps were whole laps. There are exactly as many of them as `slow` made to get here from 0.

Now put `slow` back on 0 and leave `fast` where it is. `slow` is behind by the jumps it had made, so `fast` is whole laps ahead. Move both one jump a step, and that lead stays the same.

While `slow` is on the way in, `fast` is on the loop, so they can't meet. When `slow` reaches the loop, whole laps ahead is the same position. So they meet exactly where the loop starts.

<figure data-figure="entrance"></figure>

This is Floyd's cycle detection, also called the tortoise and the hare.

Some positions, such as 3 and 7 here, form loops of their own. The walk never reaches them, and it doesn't need to.

### Why not subtract the sums?

Adding up the list and taking away 1 + 2 + … + n looks quicker. It works only if every value from 1 to n is there and one appears twice. On the hidden test `triple-trap`, `[3, 3, 3, 1, 2]`, it gives 12 − 10 = 2, but the answer is 3.

### Cost

`slow` makes at most n + 1 jumps before the meeting, and fewer than that after it. So this is O(n) time. It keeps two positions, O(1) space, and never changes the list.

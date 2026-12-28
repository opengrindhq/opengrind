## Climb, then take turns

Any row of the numbers has some gap sizes. The hard part is getting exactly `k` of them, not one more or one fewer.

You could try every order and count its gap sizes. But 10 numbers already have about 3.6 million orders, and `n` can be 10,000. We have to build a good row directly.

### Make every gap one smaller

Take the case where every gap must be a new size: `n = 4` and `k = 3`. The sizes have to be 1, 2 and 3. Only 1 and 4 are 3 apart, so they must be neighbours.

Start with the lowest number. Then take the highest number left, then the lowest left, and so on. The free numbers always sit side by side, right next to the number just placed. So with 3 of them free, the far end is exactly 3 away.

Each turn leaves one fewer free number, so the next gap is one smaller. The picture below shows it. Watch the brace shrink.

<figure data-figure="shrink"></figure>

Going back and forth like this is often called a zigzag. On `k + 1` consecutive numbers it makes the gaps `k`, `k - 1`, and so on down to 1. That is `k` different sizes.

### Climb with the rest

Usually `n` is larger than `k + 1`, so some numbers are left over. They must not add a new size.

Put them first, in order: 1, 2, 3 and so on. Every gap in that climb is 1, and the zigzag ends on a gap of 1 anyway. The climb adds no new size.

The zigzag then takes the last `k + 1` numbers, from `n - k` to `n`. The picture below runs this for `n = 7` and `k = 4`. Watch the bottom row: a cell turns teal when the row has that gap size.

<figure data-figure="climb-first"></figure>

### Why it has exactly k sizes

The zigzag gives each size from 1 to `k` once. The climb gives only 1s.

The place where they meet matters too. The climb ends on `n - k - 1`, and the zigzag starts with its lowest number, `n - k`. That gap is also 1. Starting with the highest number instead would make a gap of `k + 1` there, one size too many. For `n = 5` and `k = 2`, that row is 1, 2, 5, 3, 4, and it has gaps of 1, 2 and 3.

### One number too few

It is easy to give the zigzag only `k` numbers. But `k` numbers have only `k - 1` gaps between them, and the largest is `k - 1`. The picture below shows this slip on `n = 4` and `k = 2`.

<figure data-figure="one-short"></figure>

When `k` is 1, the zigzag gets the last two numbers, in order. The whole row is then a plain climb, as it should be.

### Cost

Each number is placed once, with constant work, so the time is O(n). The row itself holds `n` numbers, which is O(n) space. Beyond that we store only a few integers.

There are `n` enemies standing at distinct whole-number points on a number line. Enemy `i` stands at point `positions[i]`. The points are not in any particular order.

You have `k` bombs, all with the same power `r`. A bomb placed at point `c` destroys every enemy standing at a point from `c - r` to `c + r`, both ends included. A bomb can be placed at any point, not only where an enemy stands. You do not have to use all `k` bombs.

<figure data-figure="question"></figure>

Return the smallest power `r` that lets you destroy every enemy. The power is a whole number, 0 or more.

## Constraints

- `1 <= positions.length <= 10^5`
- `1 <= positions[i] <= 10^9`, all distinct
- `1 <= k <= 10^5`

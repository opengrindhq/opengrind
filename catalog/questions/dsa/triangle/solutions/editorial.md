## Try every walk

Each step looks like an easy choice: take the smaller number. But a small number can sit above large ones. The picture below follows that rule on a triangle of three rows, and it ends with the wrong walk.

<figure data-figure="cheaper-step"></figure>

So no step is safe to pick on its own. Try them all instead.

Ask for the smallest total from a number down to the bottom. Every walk from there goes through one of the two numbers it can step to. So the total is the number itself, plus the smaller of those two totals. `walk(row, col)` asks both and takes the smaller. Past the bottom row there is nothing left to add, so the answer is 0.

The picture runs this on the same triangle. Watch the blue place: both numbers above it can step to it, so it is worked out twice.

<figure data-figure="every-walk"></figure>

This is correct, because every walk is tried. But each step has two choices, so `n` rows have 2^(n-1) walks. That is O(2^n) time, hopeless for 200 rows. The calls waiting on each other take O(n) space.

## Fill a copy with the best totals

The smallest total from a number to the bottom is always the same, however the walk got there. So work it out once and keep it.

A number needs only the two totals under it. So start where the totals are known. In the bottom row, each number is its own total. Then go up a row at a time, and both totals a number needs are already there.

In the picture below, watch each purple cell. It takes its number from the triangle, then adds the smaller of the blue and orange totals.

<figure data-figure="table"></figure>

The top cell is the answer. The table gives the walk too: start at the top and always step to the smaller total.

Building each answer from smaller answers already kept is called dynamic programming.

### Why nothing is missed

A walk from a number has only two ways to start. Each total under it is already the best from there. So the smaller of the two, plus the number, can't be beaten.

Only those two totals count. Taking the smallest total in the whole row below is the trap. On `[[0], [10, 1], [1, 50, 50]]` it returns 2. But the 1 in the second row can reach only the two 50s, and the answer is 11.

There are about n²/2 numbers, and each takes one comparison and one addition. That is O(n²) time. The copy is as big as the triangle, so it takes O(n²) space.

## Keep one row of totals

Each row of totals reads only the row under it. So keep one list, `best`, and write each new row over the old one.

Go left to right. At position `j`, `best[j]` and `best[j + 1]` still hold totals from the row below. Write the new total over `best[j]`. No later number reads the old one, because the next number needs `best[j + 1]` and `best[j + 2]`.

In the picture, a total is crossed out once nothing will read it again.

<figure data-figure="one-row"></figure>

Going right to left breaks this. `best[j + 1]` would already hold a total from the current row.

When the top is done, `best[0]` is the answer. The time is still O(n²), and the list takes O(n) space.

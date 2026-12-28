## Walk every path with a running balance

Checking one string of brackets is easy. Here every path is its own string, and a grid has far too many paths to read.

Start with one path. Walk along it and keep its **balance**: brackets opened minus brackets closed. If the balance drops below zero, a bracket closed with nothing open. If it ends above zero, a bracket was never closed. So a path is valid when its balance never drops below zero and ends at zero.

The simplest way to answer is to try every path and carry the balance along. The picture below does this on the fourth example. Watch the two orange boxes near the bottom.

<figure data-figure="every-path"></figure>

It is correct, because every path is tried until one works. But the number of paths can almost double with each extra row or column. That is O(2^(m + n)) time in the worst case. The deepest walk is `m + n - 1` cells, so it takes O(m + n) space. A 100 by 99 grid has more than 10^58 paths.

## Keep the set of balances for each cell

The orange boxes show the waste. Two paths reached the same cell with the same balance, and the walk explored what follows twice. We should do that work once.

A common way to avoid repeats is to mark each cell as seen. The picture below tries it on a grid where it goes wrong.

<figure data-figure="one-visit"></figure>

The test `two-balances-one-cell` is this grid. Two paths can reach one cell with different balances, and only one of them may work. So a cell needs every balance that some path can bring to it.

That is also all it needs. From a given cell with a given balance, what can happen next doesn't depend on how the path got there. Two paths that agree on both can finish in exactly the same ways, so one of them is enough.

A path enters a cell from above or from the left. So join those two sets, then add one to each balance for `(` or take one off for `)`. Leave out any that drop below zero. The picture below fills in the same grid as the first one, row by row.

<figure data-figure="balances"></figure>

This is dynamic programming: each cell is worked out once, from cells already done. The answer is whether zero is in the last set.

### Why nothing is missed

Every path into a cell comes through one of the two cells we join, so its balance is in the set. A balance is left out only when it drops below zero, and no valid path does that.

It is tempting to keep only the lowest and highest balance. In most grids the balances between them, two apart, are all possible. But failed cells can leave a gap in the middle. The test `missing-middle` has one, and there the shortcut answers true when no path is valid.

### Cost

A path has at most `m + n - 1` cells, so a set holds at most that many balances. With `m × n` cells, that is O(m × n × (m + n)) time. Keeping every set takes O(m × n × (m + n)) space.

## Pack each set into bits

Every balance in a cell moves by the same one step. So we can move the whole set at once.

Store a set as one integer, where bit `b` is on when balance `b` is possible. Joining two sets is an OR. An open bracket shifts the bits one place left, and a closing bracket shifts them one place right. On a right shift the bit for balance zero falls off, which is the balance we had to leave out. A set stored this way is often called a bitmask.

One row of integers is enough. When we get to a cell, its column still holds the set from the row above, and the column to its left is already updated. The picture below runs this on the smaller grid. Watch one row of bits join, then move.

<figure data-figure="bits"></figure>

### Cost

A balance can reach `m + n - 1`, up to 199 here, so one 64-bit integer is too small. Use a bitset or a big integer. Each step touches at most `m + n` bits, so the time is still O(m × n × (m + n)). In practice it is much faster, because the machine moves 64 bits or so at a time. The row takes O(n × (m + n)) space.

You can also stop early when `m + n - 1` is odd, since a valid string has an even length. The code gets those grids right without it.

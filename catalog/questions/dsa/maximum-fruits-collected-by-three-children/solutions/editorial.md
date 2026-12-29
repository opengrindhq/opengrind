## Diagonal plus two triangle paths

A room pays only once, so it looks as if the three routes must be chosen together.

The simplest way is to try them all. A child with up to three moves a step has up to `3^(n-1)` routes, and we would combine every route of one child with every route of the others. Even 20 rows would never finish.

But one child has far less freedom than it seems.

### The first child has no choice

The top-left child must go down `n - 1` rows and right `n - 1` columns, in only `n - 1` steps. The picture below follows it. Watch the red rooms: a straight step wastes half a move.

<figure data-figure="only-route"></figure>

So every step is diagonal. Its fruit is a fixed sum, and those rooms are empty for everyone else.

### The other two never meet

Now take the top-right child. After `k` steps it is in row `k`. If it goes left of the diagonal, it has more columns to cross than steps left. If it lands on the diagonal, it must follow the diagonal to the end, through rooms already emptied.

Staying one column to the right is always possible and never collects less. So this child keeps above the diagonal. The bottom-left child is its mirror image and keeps below.

<figure data-figure="own-sides"></figure>

The two sides share no room. One hard question is now a fixed sum and two separate best routes.

### The best route on one side

For each room, keep the most fruit a child can hold on leaving it. The top-right child came from one of three rooms in the row above: one column left, the same column, or one column right. Take the best of those totals and add this room's fruit. Building each best total from the ones before it is called dynamic programming.

For the bottom-left child, swap the grid's rows and columns, which is called transposing it. Then the same code finds its best route.

The picture below fills both sides. The blue rooms are where the child can have come from.

<figure data-figure="both-sides"></figure>

### Why nothing is missed

Every route into a room passes through one of its blue rooms, and we look at all of them. Two routes into the same room have the same choices ahead, so the smaller total can never win.

### Two traps

Letting the other children use diagonal rooms pays for them again. The picture below shows it on a small grid with 50 in the middle.

<figure data-figure="paid-twice"></figure>

The other trap is a room no child can reach. In the first example, row 1, column 2 holds 8, but the top-right child can't get there in one step. If the code starts such rooms at 0, a route can begin from nowhere, and it returns 59 instead of 58. So mark them with -1, which no real total can be.

### Cost

Each side has about `n²/2` rooms, and each room looks at three totals. That is O(n²) time. The totals need only the row before, so they take O(n) space. The transposed copy of the grid takes O(n²). Reading the grid with row and column swapped would avoid the copy.

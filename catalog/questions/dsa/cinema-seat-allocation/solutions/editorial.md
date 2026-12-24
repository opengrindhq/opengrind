## Check every row

One row is easy to judge. The hard part is that there can be a billion of them.

Start with one row. Two groups fit only in seats 2 to 5 and seats 6 to 9, because seats 4 to 7 overlap both. Three groups never fit, since they need twelve seats and a row has ten. So every row seats 0, 1 or 2 groups:

- **Two**, when 2 to 5 and 6 to 9 are both free.
- **One**, when that fails but any of the three sets is free.
- **None**, when each set has a taken seat.

No group spans two rows, so each row can be judged alone. The simplest way walks through all of them and adds up. The picture below does it for the fourth example. Green sets are free in this row, and red ones are blocked. A grey set is free but not needed.

<figure data-figure="every-row"></figure>

Row 1 is the one to remember. Seats 3 and 8 are taken, so both outer sets are blocked. The middle set still seats a group. Forget it, and `middle-only-row` returns 2 when the answer is 3.

This takes O(n) time. With a billion rows, that is far too slow. It also needs O(k) space, where `k` is the number of reservations, to keep each row's taken seats.

## Count only the rows with reservations

Look at rows 2 and 4 again. They are empty, and both gave 2. An empty row always does, so visiting it tells us nothing.

There are at most 10,000 reservations. So at most 10,000 rows have a taken seat, even in a hall of a billion. **Look closely at those rows, and count all the others with one multiplication.**

First find the rows that matter. Read the reservations and keep a hash map, a table from a key to a value, here from a row to its taken seats. The picture below fills it. Watch what happens when a second seat comes from a row already noted.

<figure data-figure="note-rows"></figure>

Four different rows are noted, so `6 - 4 = 2` rows are empty. Count different rows here, not reservations: seven reservations would leave `6 - 7`, less than no rows.

Now start the total at 2 for each empty row, then judge the noted rows as before.

<figure data-figure="touched-rows"></figure>

### Storing the seats as bits

A row has only ten seats, so its taken seats fit in one integer. Seat 3 sets bit 3, seat 8 sets bit 8, and so on. This is called a bitmask.

Each set of seats is a mask too. `seats & LEFT` keeps the bits that are in both. If the result is 0, no seat from 2 to 5 is taken. One operation checks four seats.

### Why nothing is missed

Every row is either noted or empty, and never both. Empty rows seat exactly two groups. A noted row gets the most it can hold. Rows don't affect each other, so the sum of these is the largest total.

### Cost

Reading the reservations takes one step each. Then there is one look, at three sets, for each noted row. That is O(k) time, and O(k) space for the map. The size of the hall, `n`, only appears in one subtraction.

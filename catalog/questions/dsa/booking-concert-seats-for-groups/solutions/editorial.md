## Check the rows one by one

A row can have a billion seats, so we can't store a flag for each one. How little can we remember about a row?

Look at how seats get taken. A gather takes the leftmost free seats that fit. A scatter takes the lowest free seats. An empty row therefore fills from seat 0, and every later booking starts where the last one ended. The free seats never split into pieces: they are one run at the right end of the row. One number per row is enough, its first empty seat.

Now both calls are simple. A gather checks the rows from 0 to `max_row` and takes the first with `k` empty seats. A scatter adds up the empty seats in those rows, and fills them from row 0 only if there are enough.

The picture below runs the fourth example, one call per step. Watch the white seats: in each row they stay side by side.

<figure data-figure="each-row"></figure>

This is correct, but each call may read every row. With 50,000 rows and 50,000 calls, that is up to 2.5 billion looks. The time is O(n) per call and the space is O(n).

## A tree over the rows

The two calls ask two different questions about the rows up to `max_row`:

- Which is the first row with a run of at least `k`?
- How many empty seats are there in total?

Both get faster if we know something about a whole block of rows at once. Say the longest run in a block is 3. A group of 4 fits in none of its rows, so one look skips them all.

So build a tree over the rows. Each lowest node is one row, and each node above covers the rows of its two children. Every node keeps two numbers: the longest run in any one of its rows, and the total of their empty seats. This is called a segment tree.

A booking changes only the nodes above the row it touched. The picture below shows them for each row that loses seats.

<figure data-figure="save"></figure>

### Finding a row

A gather starts at the top. If a node's longest run is shorter than `k`, it skips the block. Otherwise it goes down, and asks the half with the lower rows first. So the first row it reaches with room is the lowest one.

The picture below follows the two gathers of the example. Both skip rows 0 and 1 with one look. The second finds nothing, because row 3 is past its highest row.

<figure data-figure="walk"></figure>

### Counting the seats

A scatter needs the total for rows 0 to `max_row`. A few blocks cover those rows exactly once, so it adds up their totals.

<figure data-figure="count"></figure>

If there are enough, it fills rows from the first one that still has space. We remember that row, `first_open`, because full rows stay full. The count promised enough seats, so the filling never goes past `max_row`.

### Two easy mistakes

The total can't answer a gather. In the fourth example, rows 0 to 2 have 4 empty seats when the second group of 4 arrives, but they are in two rows.

A scatter must count before it books. A version that books as it goes fails the same example: the refused party of 5 would use up the last 4 seats.

### Cost

The tree has about log n levels, 17 for 50,000 rows. A booked row updates one node per level.

A gather is O(log n) too. If a block lies fully inside the accepted rows and its longest run is enough, it surely holds the answer. Only a block that `max_row` cuts through can be opened for nothing, and there is one of those per level.

A scatter may fill many rows, but each row fills only once in the hall's life. All the calls together fill at most `n` rows, and each scatter leaves at most one row partly filled. So `q` calls cost O((n + q) log n) in total. The tree takes O(n) space.

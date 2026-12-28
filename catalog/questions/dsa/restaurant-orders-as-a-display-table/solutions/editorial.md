## One tally per table

Counting the orders is easy. The hard part is the shape of the answer. Every row needs a count for every food, even a 0, and both the rows and the columns must come out in order.

We could fill the display table one entry at a time. For each table and each food, read all the orders and count the ones that match. With 500 tables, 26 foods and 50,000 orders, that is 650 million reads. Nearly all of them are wasted, because each order matters to only one entry.

So turn it round. Take each order once, and let it add one to the entry it belongs to. Its table number picks the row, and its food picks the column.

### Find the columns first

We can't write a row until we know every column. The picture below uses the fourth example. A first pass collects the different foods, then sorts them. Watch how late Naan turns up. A row started before that would have had no place for it.

<figure data-figure="columns"></figure>

The sort goes by character codes, so `Tea` comes before `tea`, and they are two different foods. After it, store each food's column number, so that one lookup finds it.

### Count each order once

Now read the orders again. Each table number gets a row of counts, all 0 at first. We keep the rows in a table that finds a row by its number in one step. That is called a hash map. Watch the green count: each order changes that one and no other.

<figure data-figure="fill"></figure>

The third order repeats the first exactly, and it still counts. Putting the orders in a set would drop it, and table 10 would show one Tea instead of two.

### Write the rows by number

The rows now stand in the order the tables first appeared. Sort the table numbers, then copy each row out as text.

<figure data-figure="number-order"></figure>

The table numbers arrive as text, so it is easy to sort them as text by mistake. The picture below runs that version on the same orders.

<figure data-figure="text-order"></figure>

Turn each table number into an integer before you sort. The C++ and Java versions keep the foods and the rows in sorted collections, so they need no separate sort.

### Why it's correct

Every order adds one to exactly one count: the one for its table and its food. So each count ends as the number of orders for that pair, and a pair nobody ordered stays at 0. Every row was made with the same sorted columns, so its counts line up with the header.

### Cost

Say there are n orders, m different foods and t tables.

- **Time:** O(n + m log m + t log t + t × m). The two passes over the orders take O(n), with one or two lookups for each order. The sorts cover only the different foods and tables. Writing the answer touches all t × m counts.
- **Space:** O(t × m), for the rows of counts.

The sorted collections in C++ and Java take a little longer for each order, O(log m + log t) instead of constant time.

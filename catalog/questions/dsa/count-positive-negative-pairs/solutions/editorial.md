## Compare every pair

A value can repeat, so one position can be in many pairs, and the values it pairs with can sit anywhere in the list.

The simplest way is to check every pair of positions. Compare the value at each position with the value at every later one. If one is the negative of the other, add 1. Looking only at later positions means no pair is counted twice.

The picture below walks the second example, `[7, -7, 7, 3, -3]`. The grid has a cell for every pair: the row is the earlier position, the column the later one.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But each comparison settles only one cell. With 100,000 values there are about 5 billion cells, so this is O(n²) time. It keeps only a total, so it is O(1) space.

## Settle one value at a time

Look at the two 7s in that grid. Both pair with the same -7, and with nothing else. We compared them one by one, though every copy of a value pairs with the same positions.

So we only need to know how many copies there are, not where they sit. If a value has 2 copies and its negative has 2, each copy on one side pairs with each on the other. That makes 2 × 2 = 4 pairs, from one multiplication.

1. Walk the list once and count the copies of each value.
2. For each positive value, multiply its copies by the copies of its negative. Add the result to the total.
3. Skip the negative values.

The picture below runs steps 2 and 3 on the first example, `[4, -4, 2, -2, -4, 4]`. Its grid has only cells with one positive and one negative value, with equal values side by side. Watch 4 settle two whole rows on its turn.

<figure data-figure="settle-values"></figure>

The counts live in a hash map, a table that finds an entry by its key. Here the key is a value and the entry is its number of copies.

### Why nothing is missed or counted twice

No value is zero, so every pair has exactly one positive value. The pair is counted on that value's turn, and on no other. If the negative isn't in the list, it has 0 copies and the turn adds 0. That is why `[5, 6, -1]` gives 0.

The skip matters. The next picture shows the same list when negative values take a turn too.

<figure data-figure="both-sides"></figure>

Another near miss adds 1 for each positive value whose negative is present. That ignores copies. On `[2, 2, -2]` it returns 1, but each 2 pairs with the -2, so the answer is 2.

### Cost

Counting takes one step per number, and each different value then takes at most one look-up. Both are constant time on average, so this is O(n) time. The counts can hold up to n different values, so it is O(n) space.

Keep the total in a 64-bit integer. With 50,000 copies of 7 and 50,000 of -7, the answer is 2.5 billion, more than a 32-bit integer can hold. In C++ and Java the multiplication must be 64-bit too.

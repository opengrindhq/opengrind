## Map of stored entries

A matrix can have a million positions and only 20,000 values. The hard part is to work out the answer without visiting the zeros.

The simplest way is to write both matrices out in full and use the school rules. Adding them visits every position. Multiplying two 1000 by 1000 matrices takes 1000 products for each of a million cells, which is a billion products. Nearly all of them have a zero in them.

### Adding

A position that is zero in both matrices is zero in the sum. So only a position with an entry can matter.

Keep a map from position to total. A map, also called a hash map or dictionary, finds the value kept under a key in about one step. Here the key is the pair (row, column). Start with a copy of the stored entries, then add each entry of `other` to the total at its position.

The picture below adds the matrices of the third example. Watch what happens to (0, 0).

<figure data-figure="merge"></figure>

Two nonzero values can add up to zero, and a zero must not be returned. So the last job is to drop the zero totals and sort what is left.

### Multiplying

Take one number of the stored matrix, in row `i` and column `k`. It is only ever multiplied by the numbers in row `k` of `other`. The picture below writes out all of those products, one line for each number of the stored matrix.

<figure data-figure="every-product"></figure>

A product changes the answer only when both of its numbers are nonzero. So we want each stored entry to find the entries in one row of `other`, and nothing else.

Searching all of `other` for that row each time would be slow: 20,000 entries times 20,000 entries is 400 million checks. Instead, go through `other` once and put its entries in lists, one list for each row.

<figure data-figure="group"></figure>

Now walk the stored entries. The value `a` at `(i, k)` takes the list of row `k`. For each value `b` in it, at column `j`, the product `a × b` belongs to position `(i, j)` of the answer. Watch the total at (0, 1).

<figure data-figure="walk"></figure>

### Why it's correct

Every product with two nonzero numbers pairs one stored entry with one entry in the matching row of `other`. The walk forms that pair once and adds it to the right position. Every product it skips has a zero in it, so no total is wrong.

Three slips break it:

- **Writing over a total.** Several products can land on one position, so add to what is there. In the test `row-vector` the answer is -13, from -15 and 2. Writing over the total keeps only one of them.
- **Returning a zero.** A product of two nonzero numbers is never zero, but a total can be. In `product-cancels` the only total ends at 3 - 3 = 0, so the answer is empty.
- **Changing the stored matrix.** `add` must work on a copy. If it doesn't, the `multiply` that follows in `one-cell` starts from 7 and not 3, and returns 14 in place of 6.

### Cost

Let `a` and `b` be the number of entries in the two matrices.

Adding touches each entry once, then sorts at most `a + b` results. That is O((a + b) log(a + b)) time.

Multiplying reads each entry once and forms `p` products, where `p` counts only the pairs with two nonzero numbers. Then it sorts the `r` nonzero results. That is O(a + b + p + r log r) time. It holds when the maps are hash maps, as in the Python and JavaScript code. The C++ and Java maps keep their keys in order, so each product also costs a log factor there. If the matrices have few zeros, `p` is close to the full count, and the map saves nothing.

The maps and lists take O(a + b) space, plus one total for each position a product lands on.

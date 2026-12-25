## Check every pair

A match can sit anywhere in the list, the larger value can come first or second, and one value can belong to many pairs.

The simplest way is to try them all. Take each position, compare its value with every later one, and count the gaps that equal `k`. Looking only at later positions means no pair is counted twice.

The picture below walks the second example, `nums = [5, 8, 5]` with `k = 3`. The grid has a cell for every pair: the row is the earlier position, the column the later one.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But each comparison settles only one cell. A list of n values has `n × (n - 1) / 2` pairs, so this is O(n²) time and O(1) space. At the limit of 200 values that is 19,900 comparisons, which is quick. A list of a million values would need about 500 billion.

## Multiply the copies of values k apart

Look at the 5s in that example. With `k = 3`, the only larger value a 5 can pair with is 8. Every 5 pairs with every 8, wherever they sit. So we don't need the positions, only how many copies of each value there are.

1. Walk the list once and count the copies of each value.
2. For each value `v`, look up its partner, `v + k`.
3. Multiply the copies of `v` by the copies of `v + k`. Add the product to the total.

Watch the grid in the picture below. Nothing happens while we count. Then one product counts every 5-and-8 cell at once.

<figure data-figure="by-value"></figure>

The table that finds a value's copies in one step is called a hash map. A partner that isn't in it has 0 copies, so its product is 0.

### Why each pair counts once

Two values `k` apart are never equal, because `k` is at least 1. So every pair has one smaller value, and it is counted when that value looks for its partner.

The picture below shows this on the first example, `nums = [2, 4, 6, 8, 1, 3]` with `k = 2`. The 4 belongs to two pairs, but it looks only at 6. Its pair with 2 is counted from the 2. If each value also looked `k` below itself, the total would be 8, not 4.

<figure data-figure="each-from-smaller"></figure>

### The copies matter

It is tempting to keep each value once and ask only whether its partner is there. That finds which values match, but not how many pairs they make. The picture below tries it on `nums = [4, 5, 5, 5]` with `k = 1`.

<figure data-figure="copies-lost"></figure>

### Cost

Counting is one pass over the list. Then each different value does one lookup, and there are at most n of them. A lookup takes constant time on average, so this is O(n) time. The table holds one entry for each different value, so it is O(n) space.

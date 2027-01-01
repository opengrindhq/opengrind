## Count one position at a time

There are far too many arrays to write out, so we have to count them in groups.

What can follow a value depends only on that value. After a 2 comes any multiple of 2, whatever came before. So group the arrays by their last value, and keep one count for each value.

To make the arrays one place longer, each value `d` passes its count on to every multiple of `d`, itself included. Counting one size from the counts of the size before is called dynamic programming.

The picture below runs this on the first example. Watch the cell for 4: it collects from 1, 2 and 4, the three values that divide it.

<figure data-figure="one-longer"></figure>

Each array is counted once, because it has one last value and one value before that.

Passing the counts on once takes about `max_value × log(max_value)` additions. We do it `n - 1` times, so the time is O(n × max_value × log max_value). At the limits that is over 900 million additions, which is too slow. The space is O(max_value).

Most of that work is repeats. In an array of 10,000 values, nearly every value is the same as the one before.

## Group the arrays by how many values they use

A rise, where the value changes, at least doubles it. Starting from 1, 13 doublings reach 8,192, and one more passes 10,000. So an array has at most 13 rises, however long it is.

That splits an array into two separate choices:

1. **Which different values it uses.** In order, each is a larger multiple of the one before, such as 1, 2, 4. This is a divisor chain.
2. **Where it rises.** An array of `n` places has `n - 1` gaps between neighbours. A chain with `k` rises needs `k` of them.

The picture below takes one chain and shows every array it makes in five places.

<figure data-figure="rise-gaps"></figure>

So each chain with `k` rises makes C(n - 1, k) arrays, the number of ways to pick `k` gaps out of `n - 1`.

Now we need the number of chains with each number of rises. Count them by the value they end at. This is the same passing on as before, with one change: a value no longer passes its count to itself, because staying put is not a rise.

<figure data-figure="one-more-rise"></figure>

Last, multiply and add. For each number of rises, take all its chains times the ways to place the rises.

<figure data-figure="add-up"></figure>

### Why nothing is missed

Every ideal array has exactly one chain: its different values, in order. It also has exactly one set of gaps where it rises. Going back, a chain and a set of gaps give exactly one array. So the products count every array once.

Start the multiples at `2 * d`, not `d`. Starting at `d` lets a chain repeat a value, so constant arrays are counted again. On the first example that returns more than 13.

Don't cap the rises by feel either. With `max_value = 1024`, an array can use eleven values, 1, 2, 4 and on to 1024. The test `long-climb` catches a limit of ten.

### Cost

There are at most about `log2(max_value)` rounds. Each passes the counts on once, for O(max_value × log² max_value) in all. At the limits that is about 260,000 additions.

The binomials add O(n × log max_value) when they are built with additions only. The space is O(max_value).

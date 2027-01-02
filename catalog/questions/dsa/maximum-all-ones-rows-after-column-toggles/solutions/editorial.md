## Try the toggles each row asks for

A toggle that fixes one row can spoil another. And we can't stop early: all `k` toggles must be made.

Trying every choice of columns is hopeless. But if the answer isn't 0, some row ends all ones. So pick a row and ask what it needs. Every column where it holds a 0 must be toggled, and the other columns must end as they began.

Now count what is left over. Two toggles on one column cancel, so an even number left over can be spent safely. With an odd number, one toggle always remains. It puts a 0 back in the row.

The picture below picks each row of the fourth example in turn. It toggles that row's columns in the whole matrix and counts the rows that fill. Watch the last two columns of the table: a large count is no use when the leftover is odd.

<figure data-figure="try-each-row"></figure>

This is correct, because any set of toggles that fills a row is the set some row asked for. But every row changes a copy of the whole matrix. That is O(n² m) time and O(n m) space.

## Scan for equal rows

Look at which rows fill together in the picture above. Rows 2 and 5 do, and they are equal. That is no accident.

**Rows that are all ones after the same toggles were equal before them.** Each column was either flipped for both rows or for neither. So both held a 0 there, or both held a 1.

So we don't need to toggle anything. For each row, count its zeros and check that `k - zeros` is even and not negative. If so, count the rows equal to it.

This needs no copy, so it takes O(1) extra space. But it may still compare every row with every other, which is O(n² m) time. With 10,000 rows, that is 100 million comparisons of whole rows. Equal rows also repeat the same scan.

## Group identical rows

Equal rows give the same answer, so each kind of row needs one check. First count how many rows there are of each kind. A hash map does this in one pass: the key is the row's pattern, and the value is its count.

<figure data-figure="count-patterns"></figure>

Then go through the patterns once. Subtract a pattern's zeros from `k`. Keep its count only when the result is even and not negative.

The next picture checks the four patterns. The most common one, `1 0 1`, has three rows. Watch why it loses to a pattern with two.

<figure data-figure="check-patterns"></figure>

### Why nothing is missed

Rows that fill together are equal, so they are always in one group. And when a pattern can be used, every row in its group fills. So the best answer is the count of some usable pattern, and we check them all. If none can be used, the answer stays 0.

The trap is checking only that there are enough toggles. Take three rows of `1 0 1`, one row of `1 1 0`, and `k = 2`. Each pattern needs one toggle and leaves one over. Ignoring that gives 3, but the answer is 0.

Don't simulate the leftover toggles either. `k` can be a billion, and only whether the leftover is even matters.

### Cost

Building the keys reads each cell once, and counting zeros reads each pattern once. That is O(n m) time with a hash map. The C++ code uses an ordered map, which adds a log n factor. The map may hold every row, so it takes O(n m) space.

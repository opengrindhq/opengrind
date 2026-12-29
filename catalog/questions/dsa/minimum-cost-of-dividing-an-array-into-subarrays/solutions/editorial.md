## Try every cut for every piece count

One more cut makes the pieces before it cheaper, but every piece after it pays `k` more. So you can't tell where to cut by looking at one place.

Start from the last piece. Say it covers the numbers from cut `a` up to `b`, where cut `a` stands after the first `a` numbers. Its price is a **rate** times the cost of those numbers. The rate is the sum of the first `b` numbers, plus `k` times the piece's number.

To know that number, we must know how many pieces came before. So keep a table: a row for each number of pieces, a column for how many numbers they cover. Each box holds the cheapest total. To fill one, try every place the last piece could start. What was paid before that cut is already in the row above.

The picture below fills the table for the fourth example. Watch the blue boxes in the row above: they are what was paid before each cut.

<figure data-figure="every-cut"></figure>

The answer is the least number in the last column, because any number of pieces is allowed. Filling a table from smaller answers like this is called dynamic programming.

It is correct, since no last cut is skipped. But 1000 numbers mean about half a million boxes, and each tries up to 1000 cuts. That is O(n³) time. Only two rows are kept at once, so the space is O(n).

## Layer by piece count, with a convex hull of earlier cuts

Stay in one row of the table. For each box we compare cuts, and the total for a cut is what was paid before it, plus the rate times the cost after it.

Compare two cuts. The later one has usually paid more already, but it has less cost after it. So its total grows more slowly as the rate rises. Once it is cheaper, it stays cheaper at every higher rate.

The picture below draws three cuts as lines over the rate. Watch the orange one.

<figure data-figure="lines"></figure>

Cut 3 passes cut 2 before cut 2 can pass cut 1. So cut 2 is never the lowest line, and we never need its total.

This gives two reasons to drop a cut:

- **It is passed.** Along a row, `b` moves right, so the rate only rises. A leader that falls behind never leads again.
- **It is squeezed out.** A new cut beats it before it could beat the cut ahead of it.

So each row keeps a short list of cuts. The leader is at the front, and new cuts join at the back. The picture below fills the same table this way.

<figure data-figure="kept-cuts"></figure>

The lowest edge of a set of lines is called a convex hull, or an envelope. Keeping only its lines is the convex hull trick.

### Why nothing is missed

A passed cut is beaten by the next one now, and at every higher rate. A squeezed-out cut is beaten at every rate by one of its two neighbours: the older one at low rates, the newer one at high rates. So the cheapest cut is always still in the list.

The cuts left in the list take the lead in order. So when the front one beats the second, it beats all the others too.

The new cut meets the old one at a rate found by dividing two differences. The code multiplies both sides out instead, so nothing is rounded.

The rate must include the piece's number. Charge every piece as if it were the first, and `nums = [1, 1]`, `cost = [1, 1]`, `k = 3` gives 9. The answer is 10.

### Cost

In each row, a cut joins the list once and leaves at most once. So a row takes O(n) time, and all `n` rows take O(n²). The two rows of the table and the list take O(n) space.

### Can the count go away?

It can. Each new piece raises the rate of everything after it by `k`. So charge that at once: a piece that starts at cut `a` pays `k` times all the cost from `a` to the end of the list. Its own rate is then only the sum of the first `b` numbers.

Now a price no longer depends on how many pieces came before, so one row is enough. Trying every last cut takes O(n²) with no lines at all. With the list of lines on top, it takes O(n).

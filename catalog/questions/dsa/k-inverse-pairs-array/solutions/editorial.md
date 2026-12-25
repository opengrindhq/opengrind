## Check every arrangement

Checking one arrangement is easy. The hard part is that there are far too many of them to check.

Start with the direct way anyway. Take the numbers in every order, count the inverse pairs in each, and count the orders with exactly `k`.

The picture below does this for three numbers and `k = 1`. Each arrow is an inverse pair. Watch how many arrangements end up in each column: 1, 2, 2 and 1.

<figure data-figure="every-order"></figure>

It is correct, because no order is skipped. But `n` numbers have `n!` orders, and each takes O(n²) to check. That is O(n! · n²) time and O(n) space. Twelve numbers already have 479 million orders.

## Build each row, summing the window every time

We don't need the arrangements, only how many there are with each number of pairs. So build those counts one number at a time.

Take an arrangement of the smaller numbers and put in the next one, the largest so far. The picture below tries every place for it.

<figure data-figure="where-it-goes"></figure>

The largest number makes one pair with each number after it. The other pairs don't change. So the number `size` adds between 0 and `size - 1` pairs, and each amount comes from exactly one place.

Now turn that round. To end with `j` pairs, the arrangement without `size` had between `j - (size - 1)` and `j`. Add up those counts from the row before. Counts below 0 pairs don't exist, so the window starts at 0 or later.

The picture below fills the rows for `n = 4` and `k = 3`. Row 3 comes out as 1, 2, 2, 1, the same as the columns above. Watch the orange boxes: they would need more new pairs than one number can make.

<figure data-figure="sums"></figure>

Nothing is missed or counted twice. Take the largest number out of any arrangement and exactly one smaller arrangement is left, so each is counted in one box. Building answers from smaller ones like this is called dynamic programming.

If the window has no limit, impossible totals get counted. For `n = 2` and `k = 2` that mistake returns 1, but two numbers have only one pair between them, so the answer is 0.

There are `n × k` boxes, and each adds up to `n` others. That is O(n² · k) time, and O(k) space for two rows. For 1000 numbers it means hundreds of millions of additions.

## Build each row with a running sum

Next to each other, two windows hold almost the same boxes. We were adding those boxes again every time.

Instead, make one pass over the old row and keep running totals, called prefix sums. The total up to column `j` holds the window and everything to its left. Take off the total of the part to its left, and the window is what remains.

The picture below runs the same example. Watch grey minus orange: that is always the sum of the blue boxes.

<figure data-figure="window"></figure>

The sums are the same as before, so the answer is correct for the same reason. In the code, `running[i]` is the sum of the first `i` counts. So the total up to and including `j` is `running[j + 1]`, and the part to take off is `running[low]`.

The counts grow fast, so keep each one modulo 1,000,000,007. You may reduce the running totals too, but then the one you take off can be the larger. In C++, Java and JavaScript the remainder is then negative, so add the modulus before taking it again.

Each number takes one pass for the running totals and one for the new row. That is O(n · k) time and O(k) space.

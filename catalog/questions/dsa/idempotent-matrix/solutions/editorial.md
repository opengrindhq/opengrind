## Multiply and compare

The rule is short, but every entry of the product needs a whole row and a whole column of the matrix. With a thousand rows, that is a lot of multiplying.

Start with the rule as written. For each entry of the product, multiply its row by its column, number by number. Call each of those small multiplications a term. Add up the terms and compare the sum with the matrix.

One entry that differs settles the answer, so the code returns false there. It returns true only when every entry has matched.

The picture below runs this on a matrix that fails at its last entry. Watch the lower grid: each step works out one column of terms.

<figure data-figure="every-entry"></figure>

### Cost

There are N × N entries, and each takes N terms. That is O(N^3) time, a billion terms when N is 1000. The sum is one number, so the extra space is O(1).

Stopping early helps only when the answer is false. A matrix that passes needs every entry, and `zero-matrix` has a million of them.

## Add up whole rows

Look at the last picture again. Eight terms were worked out, and only two of them have no 0 in them. We would like to rule out the others without visiting each one.

Take the terms in another order. The number in row `i` and column `k` of the left copy only ever multiplies row `k` of the right copy. So it adds one whole row of terms to row `i` of the product, one term to each entry.

The picture below builds one row this way on the second example. Each colour is one left number, the right row it goes with, and their terms.

<figure data-figure="one-row"></figure>

Now the saving is easy to see. If the left number is 0, its whole row of terms is 0. One check rules them all out.

The next picture goes back to the first matrix and takes a whole row of terms in each step.

<figure data-figure="whole-rows"></figure>

Only four of the eight terms were worked out, and it took four checks to know which.

### Why it's correct

Each entry still gets the same terms, only in another order, and order doesn't change a sum. The terms left out are all 0, so they don't change one either. When the last left number of a row is done, the running row is exactly that row of the product. Comparing it checks all of its entries at once.

A 0 rules out its own terms, not the ones after it. Stopping the row at the first 0 loses the later numbers. On `zero-first-trap` that turns true into false.

Every row needs its check. The first row of `first-row-trap` matches, and the second doesn't. Comparing only the diagonal, the entries whose row and column have the same number, is another near miss:

<figure data-figure="diagonal"></figure>

### Cost

The code checks each of the N × N numbers once as a left number. Each number that isn't 0 costs N more steps. With only a few of those in each row, that is close to N × N steps in all. On `diagonal-matrix`, each row has at most one number that isn't 0, so about a million steps replace a billion.

If nothing is 0 and the matrix passes, every term is still worked out. The worst case stays O(N^3), the same as before. The running row takes O(N) extra space.

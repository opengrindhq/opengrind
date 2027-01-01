## Reduce every number

Checking one number is easy: keep replacing it with its count of 1s until it is 1. The hard part is how many numbers there are. With 800 binary digits, `n` can pass 10^240.

Start with the plain way anyway. Go from 1 to `n - 1`, follow each number down and count its steps. Keep the number when it took at most `k`.

The picture below does this for the first example, where `n` is 10 and `k` is 2. The numbers stand in rows by how many 1s they have. Watch which numbers in a row get the same verdict.

<figure data-figure="every-number"></figure>

Only 7 is crossed out, so the answer is 8.

This is correct, because every number is checked. Writing out one number's digits takes O(log n), so all of them take O(n log n) time. The space is O(1). But `n` doubles with every extra digit, so even 60 digits would take centuries.

## Count by number of one bits

Look at the rows again. Above 1, the first step turns a number into its count of 1s. From there, only that count matters. So 3, 5, 6 and 9 all become 2, and all end the same way.

That splits the question in two. Which counts finish in time? And how many numbers below `n` have each count?

### Which counts finish in time

The first step is spent, so a count has `k - 1` steps left to reach 1. A count of 1 needs none. Any bigger count `c` takes one step to a smaller count, and we already know what that one needs.

With 4 digits, the counts go up to 4. The picture fills one box for each.

<figure data-figure="steps-left"></figure>

### How many numbers have each count

Any number below `n` copies some digits of `n` from the left. Then it has a 0 where `n` has a 1. After that place, every digit is free.

So first we need the ways to fill some free places with exactly `j` ones. The last place holds a 0 or a 1, which gives a sum of two boxes from the row above. These are the binomial coefficients, and the rows form Pascal's triangle.

<figure data-figure="ways"></figure>

Now walk the digits of `n`. At each 1, put a 0 there instead and count the ways to fill the rest. The 1s already copied count too, so they shift the row each way lands in. Watch a block of numbers join the grid at each 1, and nothing at each 0.

<figure data-figure="below-n"></figure>

Each number below `n` is added exactly once. It first differs from `n` at one place only, and that place is where it is counted. `n` itself never differs, so it is never added. Adding it is the usual slip: for `s = "100"` and `k = 1` it gives 3, and the answer is 2.

### Keep or drop whole rows

Last, add up the rows whose count finishes in time. The row with no 1s is skipped, since it holds only 0.

<figure data-figure="add-up"></figure>

The limit is `k - 1` here, not `k`. Comparing with `k` would keep the 7 as well, and give 9 in the first example.

The counts grow past any built-in integer, so take the remainder after each addition.

### Cost

Let `L` be the number of digits. The triangle has about `L²` boxes, each one addition. The walk adds at most `L` ways at each of `L` digits. That is O(L²) time, and O(L²) space for the triangle. For 800 digits it is under a million additions, where the plain way would need about 2^800 checks.

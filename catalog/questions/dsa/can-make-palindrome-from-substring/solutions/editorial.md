## Count the letters of each part

Trying every arrangement of a part would take forever. But we don't need the arrangement, only whether one exists. So what does a palindrome need?

It needs partners. Each letter must have an equal letter at the mirrored place. Only the middle letter of an odd length stands alone.

The picture below takes one part of the fourth example. Watch how many letters one change settles.

<figure data-figure="pair-up"></figure>

A letter that appears an even number of times pairs up completely. A letter that appears an odd number of times leaves one letter over. We call that an odd letter.

One change turns an odd letter into another odd letter, and both now have even counts. No single change can settle more than two. One odd letter may stay, in the middle. So the changes needed are the number of odd letters, halved and rounded down.

That gives the simplest answer. For each query, count the letters in its part, count the odd ones, halve, and compare with `k`. The picture below does this for four queries.

<figure data-figure="recount"></figure>

Look down the columns: most letters are read for several queries. With 100,000 letters and 100,000 long queries, that is up to 10 billion reads. The time is O(n × q), where `q` is the number of queries. The space is O(1), for at most 26 counts.

## Prefix parity masks

The string never changes, so we can learn something about it once. What we need is small. The exact counts don't matter, only whether each one is odd or even.

So keep one flag per letter, odd or even. Read the string from the left. Each letter switches its own flag and leaves the other 25 alone. Store the flags after every letter.

<figure data-figure="flags"></figure>

Now take a query. Look at the row just before the part, and at the row at its end. Between them, only the letters of the part were read. A flag that differs was switched an odd number of times, so that letter is odd in the part. A flag that is the same was switched an even number of times.

The picture below answers the same four queries. The purple row is the one before the part, and the blue row is the one at its end. Where they differ, the letter is odd in the part.

<figure data-figure="compare"></figure>

### One number for each row

There are 26 letters, so a row fits in one integer, called a mask. The letter a uses the lowest bit, b the next, and so on. That is why the pictures put a in the last column. A bit is 1 when its letter is odd so far.

XOR, written `^`, does both jobs. `mask ^ bit` switches one flag. `masks[left] ^ masks[right + 1]` has a 1 exactly where two rows differ. Counting its 1 bits gives the number of odd letters.

Being odd or even is called parity, so these stored rows are prefix parity masks. The method is a prefix XOR.

### Three slips that break it

- **Paying for every odd letter.** One change settles two. On `ab` with `k` = 1, comparing 2 odd letters with 1 says false, but `aa` works.
- **Rounding up.** One odd letter is free, in the middle. On `abc` with `k` = 1, rounding 1.5 up to 2 says false, but `aba` works.
- **Stopping one letter short.** `masks[i]` covers the first `i` letters, so the row that includes position `right` is `masks[right + 1]`. On `mnop` with `k` = 1, using `masks[right]` misses the p and says true.

### Cost

One pass stores the rows, and each query compares two of them. The time is O(n + q). The space is O(n), one integer more than the string has letters.

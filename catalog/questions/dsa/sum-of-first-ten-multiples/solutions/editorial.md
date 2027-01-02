## Multiply the total once

Nothing here is hard to compute. The question is whether you see what the ten multiples share.

Start with the plain way: count from 1 to 10, multiply each count by `n`, and add the results. That is ten multiplications and ten additions for every `n`. It is correct, and it is fast, because ten never grows. So the better way won't save time you could notice. It saves the loop, and the mistakes a loop invites.

### What the multiples share

Each multiple is `n` times a count, so it is that count added `n` times. Seven threes make 21, the third multiple of 7.

The picture below writes this out for the first example. Look down a column to see a multiple, then look along a row.

<figure data-figure="two-ways"></figure>

The rows are all the same: the numbers 1 to 10. Add them up once, and multiply by the number of rows. This is the distributive law: `n * 1 + n * 2 + ... + n * 10` equals `n * (1 + 2 + ... + 10)`.

### Where 55 comes from

You can add 1 to 10 by hand. Pairing them is quicker, and it still works when the list is much longer.

<figure data-figure="five-pairs"></figure>

Adding numbers that go up by the same amount each time is called an arithmetic series. Pairing the two ends works for any of them. Here it gives 55, so the whole solution is `return n * 55`.

### Why it is correct

The columns and the rows total the same cells, so they must agree. Nothing in that depends on `n` being 7. A different `n` only adds or removes equal rows, and each row still totals 55.

### The traps

If you do write the loop, let the count decide when it stops, never the size of a multiple. A cap of 1000 looks safe, because it passes both examples. Once `n` is above 100, the tenth multiple is above the cap. The picture below runs such a loop with `n = 250`.

<figure data-figure="stops-early"></figure>

The count has a trap of its own. In Python, `range(1, 10)` ends at 9, so the tenth multiple is missing. With `n = 7` that gives 315 instead of 385.

### Cost

There is one multiplication, whatever `n` is, so this is O(1) time. Nothing is stored, so it is O(1) space. The loop is O(1) too, since it always makes ten passes. The largest answer is 1000 × 55 = 55000, which fits easily in a 32-bit integer.

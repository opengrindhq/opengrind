## Write the sequence out and multiply

A query can end at position 10^15. No array can hold that many entries, and nothing in the query says which number an entry comes from.

The simplest way is to follow the rules. Write out the power lists of 1, 2, 3 and so on, and count positions as you go. Multiply the entries that fall inside the query, taking the remainder each time.

The picture below walks the first example. The upper grid has a column for each number, and its entries are read from top to bottom. The lower grid holds the same entries by position.

<figure data-figure="walk"></figure>

This is right, but it writes every entry up to the end of the query. That is O(to) time. It keeps only the current power list, so the extra space is O(log to). A query near 10^15 would run for months. We need to pass most of the sequence without looking at it.

## Sum exponents and find the block by bits

Every entry is a power of two. Multiplying powers of two adds their exponents, so the whole product is 2 raised to a sum. A sum is easier than a product, because we can subtract. The picture below does it for the first example.

<figure data-figure="range-sum"></figure>

So one question is left: what do the exponents of the first `count` entries add up to? Asking it twice gives any range. This is the prefix sum idea, without storing the sums.

### Counting without looking

Go back to the grid of power lists and read along the rows.

<figure data-figure="one-block"></figure>

Take a block of `size = 2^b` numbers that starts at `x`, where `x` is a multiple of `size`. A power in `x` itself is shared by the whole block, so its row is full. Each of the `b` powers below `size` is in exactly half of the numbers. With `ones` powers in `x`, the block holds `ones × size + b × size / 2` entries.

Its exponents add up the same way. A full row adds its exponent `size` times, and a half row adds its exponent `size / 2` times. The exponents of the half rows are 0 to `b - 1`, which add up to `b × (b - 1) / 2`.

### Jumping to the position

Now jump. Try block sizes from 2^50 down to 1. If the next block fits in what is left of `count`, pass it whole and move `x` forward. When no block fits, the entries still missing are the first few in the power list of `x`.

The picture below finds both sums for the first example. Watch the columns: each blue block is passed in one step.

<figure data-figure="jump"></figure>

The last step is to raise 2 to the difference, modulo `mod`. Repeated squaring does that: square the base for each bit of the exponent, and multiply it in where the bit is 1.

### Why it lands in the right place

Each size is needed at most once. Two neighbouring blocks of one size would make a block of the next size up, and that one was already tried and was too long. So after size 1, not even the single number `x` fits. The missing entries are therefore fewer than the list of `x` holds.

Order matters inside that last list. It runs from the smallest power up, so the missing entries are its lowest bits. Query `[2, 2, 10]` asks for the first entry of the list of 3, which is 1. Taking the largest power first returns 2.

### Cost

Each sum tries 51 block sizes and then reads at most 51 bits. A query needs two sums and one power. That is a few hundred steps however long the range is, so the time is O(log P) per query, where P is the largest position. Only a few running totals are kept, so the extra space is O(1). The exponent sums pass 2^53 near the largest positions, so they need 64-bit integers.

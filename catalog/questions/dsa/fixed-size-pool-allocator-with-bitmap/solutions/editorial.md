## Lowest free row in one integer

Handing out rows 0, 1, 2 is easy. But rows come back in any order, and each `my_malloc` must still find the lowest free one.

What does a call need to know about a row? Only one thing: is it in use? A list of 32 flags is the simple answer. `my_malloc` looks from row 0 up and takes the first free one. `my_free` reads one flag and clears it.

That list is correct, and with 32 rows it is fast. It is only bulky, because each flag is a yes or a no, and one bit can say that. **Thirty-two yes-or-no answers fit in one 32-bit integer.** Bit `r` is 1 while row `r` is in use. A record like this, one bit per item, is called a bitmap.

### Reading one row

An integer has no `bits[row]`. So shift it right by `row` places. The bit we want is now the last one, and `& 1` keeps only that bit.

The picture below runs the third example, one look at a time. Watch the last allocation. It passes row 0, then stops at row 1, although rows above it are free too.

<figure data-figure="looks"></figure>

The answer is always the lowest free row, because the loop starts at 0 and stops at the first free one. If it passes all 32 rows, none is free, and it returns `-1`.

### Changing one row

To change one row alone, combine the integer with a number that singles out that row. Such a number is called a mask. Shifting a 1 left by `row` places puts it over that row's bit.

- **Take the row:** OR with `1 << row`. The single 1 sets that bit, and the zeros keep all the others.
- **Release the row:** AND with `~(1 << row)`, the same number with every bit swapped. The single 0 clears that bit, and the ones keep all the others.

The picture below runs the same calls. Compare the lines before and after: a call changes one place at most.

<figure data-figure="writes"></figure>

`my_free` must read the bit before it writes. Suppose it flipped the bit without looking. Then the second release of row 1 would mark it in use again. On `example-3`, the last call would return 3 instead of 1.

### The last row

Row 31 is where near-misses break. The picture below shows the integer after 31 allocations, with only that row free.

<figure data-figure="last-row"></figure>

A loop over `range(31)` never looks there, so it calls the pool full. On `fill-row` it returns `-1` where 31 is right.

In Java and JavaScript, row 31 is also the sign bit, so `1 << 31` is negative. A test such as `(bits & mask) > 0` then calls row 31 free while it is in use. On `fill-and-overflow` that version hands out row 31 twice. Shifting right and keeping the last bit avoids the sign.

### Cost

`my_malloc` looks at no more than 32 rows, however many calls came before. That is a fixed limit, so it takes O(1) time. `my_free` looks at one row, which is also O(1). The state is one integer, so it takes O(1) space.

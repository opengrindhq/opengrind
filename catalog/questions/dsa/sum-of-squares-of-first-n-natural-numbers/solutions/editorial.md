## Add each square by counting

The total has one square for each number up to `n`, and no two are alike. So the plain way is to build each square and add it.

A square is a number added to itself. For each `i`, add `i` to `total`, `i` times. That puts `i × i` in the total.

The picture below runs `n = 7`. Watch the shape the added numbers make.

<figure data-figure="row-by-row"></figure>

It is correct because each `i` from 1 to `n` gets one row, and that row adds up to `i × i`. The loop must include `n` itself. `example-3` catches a loop that stops one short: it returns 0, not 1.

There is one addition for every box. For `n = 500000`, that is about 125 billion. So it takes O(n²) time, and O(1) space for the one total.

Adding `i * i` in one go needs only `n` steps, and that is fast enough at this size. But the work still grows with `n`. The triangle in the picture shows a way to skip the loop.

## Add three triangles at once

One triangle is awkward to add, because its rows hold different numbers. Three triangles, each turned a different way, are easy: the three numbers in a box always add up to the same sum.

The picture below shows it for `n = 4`. Watch the three numbers that share a box as we move down and right.

<figure data-figure="turned-triangles"></figure>

So two facts give the answer. Each box adds up to `1 + n + n`, which is `2n + 1`. And there are `n(n + 1) ÷ 2` boxes. Three triangles hold that many times `2n + 1`, and one triangle is a third of it.

The next picture shows where the number of boxes comes from, for `n = 7`, then finishes the sum.

<figure data-figure="by-formula"></figure>

The answer is `n × (n + 1) × (2n + 1) ÷ 6`. An expression like this, which gives a sum without a loop, is called a closed form.

### Why it is correct

The top box holds 1, `n` and `n`. A move down or right raises one number by 1 and lowers another by 1. So every box has the sum of the top box, for any `n`.

The product always divides by 6 with nothing left over. It is 6 times the total of one triangle, and that total is a whole number. When `n = 1`, there is one box, and 1 × 2 × 3 ÷ 6 is 1.

### Two near misses

**Halving n first.** Dividing early keeps the product small, but an odd `n` has no whole half. The test `odd-trap` catches it: this returns 9, not 14.

<figure data-figure="half-row"></figure>

So multiply everything first, and divide once at the end.

**Using a 32-bit total.** A signed 32-bit integer stops at 2,147,483,647. The test `overflow-trap` has `n = 2000`, and its answer is 2,668,667,000. A 32-bit total wraps around to a negative number.

The product is 6 times larger than the answer, so it overflows even sooner. For `n = 500000` it is about 2.5 × 10¹⁷, which fits in 64 bits. In C++ and Java, copy `n` into a 64-bit variable before multiplying. In JavaScript, a plain number is exact only up to about 9 × 10¹⁵, so the product uses BigInt. The answer goes back to a plain number, so past that size its last digits can be rounded.

### Cost

There are a few multiplications and one division, however large `n` is. That is O(1) time and O(1) space.

## Test every value up to the bound

A powerful number is one power of `x` plus one power of `y`. We are given the value, but not which two powers make it.

The simplest way is to test every value from 1 to `bound`. Take a power of `x` away from the value. If what is left is a power of `y`, the value counts. If no power of `x` works, it doesn't.

The picture below tests every value of the third example, where `x` is 5, `y` is 2 and `bound` is 9. Watch the arrows in the lower row: a value counts when one of them stands at a tinted power of 2.

<figure data-figure="every-value"></figure>

This is correct, because every value gets its own test. But the work grows with the bound. A bound of a million means a million tests. When `x` is 2, each may try up to 20 powers.

That is O(bound · log bound) time. Beyond the answer, it stores only the two lists of powers, so it takes O(log bound) space. With a large bound almost every test finds nothing, so we want to skip those.

## Combine the short lists of powers

Look at how few powers there are. Each one is the last one times the base, so they grow fast. The picture below lists the powers of both bases up to 9.

<figure data-figure="few-powers"></figure>

Even for a bound of a million, base 2 has only 20 powers. Every other base has fewer.

So turn the search around. Every powerful number is one power from each list, added. Try each way to pick the two, and every answer appears without testing a single value.

The picture below has a row for each power of 5 and a column for each power of 2. Watch the value 9, which two different cells make, and the last cell, which goes past the bound.

<figure data-figure="combine"></figure>

A set, a collection that keeps one copy of each item, holds the sums. So a value made twice is still listed once.

### Why nothing is missed

Take any powerful number up to `bound`. Both of its powers are at least 1, so each is smaller than the number itself. That puts both in our lists, and their sum in the grid.

The two exponents are free to differ, so the whole grid is needed. Adding only powers with the same exponent misses 3 = 2 + 1 when `x` is 2 and `y` is 5. The test `mixed-exponents` catches that.

A base of 1 needs care. Multiplying by 1 never gets past the bound, so the loop that lists the powers would never end. Its only power is 1, so stop after listing it. The test `base-one-both` checks this.

A sum equal to `bound` is allowed, so compare with `<=`. The test `exact-bound` has one.

### Cost

Each list has at most about log bound powers, so there are about log² bound sums. That is O(log² bound) time, and O(log² bound) space for the sums kept. For a bound of a million, it is at most 400 sums instead of a million tests.

Some versions of the code also hand the sums back in order. The task doesn't ask for that, and with so few sums it costs almost nothing.

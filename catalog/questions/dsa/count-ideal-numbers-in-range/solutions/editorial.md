## Check every number in range

Ideal numbers follow no even spacing, so you can't tell at a glance where the next one is. But it is easy to test one number.

Divide it by 3 as often as 3 goes in. Then do the same with 5. If 1 is left, the number was built from 3s and 5s alone. If anything else is left, some other factor is in there, and no 3 or 5 can make it.

The picture below tests every number from 25 to 30. Watch the lower row, which holds what is left of each number.

<figure data-figure="check-each"></figure>

Look at 30. It divides by both 3 and 5, yet 2 is left, so it doesn't count. Being a multiple of 3 or 5 is not enough.

This is correct, because every number in the range is tested. But the range can hold a billion numbers, and each one takes a few divisions. That is O((high - low) log high) time and O(1) space. Nearly all of that time goes on numbers that don't count.

## Enumerate the powers

Turn the question around. Instead of asking whether each number is ideal, build the ideal numbers and ask whether each is in the range.

There are few of them, because powers grow fast. Only 19 powers of 3 and 13 powers of 5 fit under a billion. Every ideal number is one of the first times one of the second.

Put them in a grid. Moving right multiplies by 5, and moving down multiplies by 3. Start each row at a power of 3 and keep multiplying by 5 until the value passes `high`. Listing every candidate like this is called enumeration.

The picture below runs this on the first example, from 10 to 100. Green boxes are in the range, and grey ones are below it. Watch where each row stops.

<figure data-figure="products"></figure>

Testing each number would take 91 tests here. The grid needs only 10 products, and 6 of them are in the range.

### Why nothing is missed or counted twice

An ideal number has a fixed number of 3s and a fixed number of 5s. Those two counts name one row and one column, so it has exactly one box.

A row can stop at its first value over `high`, because every value further right is bigger. The rows can stop the same way, once the power of 3 itself is over `high`.

A value below `low` is different. It isn't counted, but the row must go on, since the next value may be in the range.

### Traps

Both ends belong to the range. When `low` and `high` are both 243, the answer is 1. Comparing with `v > low` gives 0.

In C++ and Java, use a 64-bit type for the product. The last multiplication in a row starts from a value up to a billion, and five times that doesn't fit in 32 bits.

### Cost

The grid has about log(high) rows and log(high) columns, so the time is O(log² high). For a billion, that is 138 products. Only the current power, the current product and the count are stored, so the space is O(1).

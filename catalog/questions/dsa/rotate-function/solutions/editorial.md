## Rotate and add up each time

One rotation changes the index of every element, so every part of the total changes at once. That makes it look as if each rotation needs a fresh sum.

The simplest way does exactly that. For each `k` from 0 to `n - 1`, build the list after `k` rotations. Multiply each value by its index, add up, and keep the largest total.

The picture below runs this on `[3, 8, 1, 5]`. Each step fills one row. Watch how little changes from one row to the next.

<figure data-figure="every-rotation"></figure>

It is correct, because every rotation is tried. But each one reads the whole list. For 100,000 elements that is 10 billion multiplications, or O(n²) time. The rotated copy takes O(n) space.

## Update the value from the last rotation

Look at two neighbouring rows again. One value jumped to the front. Every other value slid one index right, so it counts exactly once more than before.

That gives a shortcut. Pretend that all the values slide right, the last one too. Then the total grows by one copy of each value, which is the sum of the list. Now fix the last value. It was heading for index `n`, but it really goes to index 0, so take `n` copies of it away.

<figure data-figure="one-rotation"></figure>

For a list whose sum is `total`, the element that moves in rotation `k` is `nums[n - k]`. So:

`F(k) = F(k - 1) + total - n × nums[n - k]`

Such a rule, which gives each value from the one before it, is called a recurrence. We add up `F(0)` once, then apply the rule `n - 1` times and keep the largest value.

The picture below runs it on the same list. A value at index 2 is drawn as 2 copies, so the tinted cells that aren't crossed out add up to `F`. Each step puts one green copy on every column, then crosses out the one column that is now `n` high.

<figure data-figure="carry-total"></figure>

### Why it's correct

`F(0)` is added up in full, so it is right. Each step then gives every value the count that matches its new index: one more for those that slid, and 0 for the one that moved. So each `F(k)` is exact, and none of the `n` rotations is skipped.

### Two slips to avoid

The factor `n` matters. The code has just added one more copy of the moved value, so taking a single copy away only cancels that. On `[3, 8]` this slip returns 11, but the answer is 8.

Don't stop when a total drops, either. The totals can fall and then rise higher. On `[5, 0, 5]` they are 10, 5 and 15, so stopping at the first drop returns 10.

### Cost

One pass finds the sum and `F(0)`. Each of the other `n - 1` rotations then takes constant work, so this is O(n) time. We store only a few numbers, so it is O(1) space.

The total can reach about 5 × 10^11, so C++ and Java need a 64-bit integer.

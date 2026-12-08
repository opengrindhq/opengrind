## Add up each range when asked

Keep the array. For each query, loop from `left` to `right` and add up the numbers. That is correct and needs no setup.

Each query costs O(n) time, so the worst case at the limits is 10,000 queries over 10,000 numbers, about 10⁸ additions. That is the cost the next approach removes. It is the right first answer when the queries are few.

## Stored running totals

Do the work once, when the object is built. Let `totals[k]` be the sum of the first `k` numbers, with `totals[0] = 0`. Each total is the one before it plus the next number, so building them takes O(n) time.

The sum from `left` to `right` is everything up to `right`, minus everything before `left`:

`sum_range(left, right) = totals[right + 1] - totals[left]`

Each query is then two lookups and one subtraction, O(1) time. The space is O(n) for the totals.

On the first example, `nums = [4, -1, 6, 2, 0, 3]`, the totals are `[0, 4, 3, 9, 11, 11, 14]`. For `sum_range(1, 3)`, that is `totals[4] - totals[1] = 11 - 4 = 7`. For `sum_range(0, 5)`, it is `totals[6] - totals[0] = 14 - 0 = 14`.

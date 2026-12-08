## Move the next right-sign value into place

Walk the output one slot at a time. For each slot, the sign it needs alternates: positive for even slots, negative for odd ones. Find the first value at or after that slot with the needed sign, take it out, and insert it into the slot. The values in between shift one place right and keep their order.

Each value you take is the first one of its sign left in the list, so the order within each sign is kept. The answer is correct. But every insert and removal can shift up to n values, and there are n slots, so the time is O(n²). The extra space is O(n) for the copy.

## Split by sign, then weave

Make two lists in one pass: the positive values in order, and the negative values in order. Because each list is built in input order, each sign keeps its place among its own values.

The counts are equal, so the two lists have the same length. Take one positive, then one negative, and repeat. The output starts with a positive, and every neighbour pair has opposite signs.

On the example `nums = [-4, 6, -2, 8, 1, -9]`, the positives are `6, 8, 1` and the negatives are `-4, -2, -9`:

| Step | Positive taken | Negative taken | Output so far |
|---|---|---|---|
| 1 | 6 | −4 | 6, −4 |
| 2 | 8 | −2 | 6, −4, 8, −2 |
| 3 | 1 | −9 | 6, −4, 8, −2, 1, −9 |

The answer is `6, -4, 8, -2, 1, -9`.

The time is O(n): one pass to split and one pass to weave. The extra space is O(n) for the two lists and the output.
